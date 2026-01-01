using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using AppMvc.ViewModels;
using Models.Interfaces;
using Models.DTO;
using AppMvc.SeidoHelpers;

namespace AppMvc.Controllers
{
    public class FriendsController : Controller
    {
        private readonly IFriendsService _friendsService;
        readonly ILogger<FriendsController> _logger;
        private readonly IAddressesService _addressesService;
        private readonly IPetsService _petsService;
        private readonly IQuotesService _quotesService;

        public FriendsController(IFriendsService friendsService, ILogger<FriendsController> logger, IAddressesService addressesService, IPetsService petsService,IQuotesService quotesService)
        {
            _friendsService = friendsService;
            _logger = logger;
            _addressesService = addressesService;
            _petsService = petsService;
            _quotesService = quotesService;
        }

        public async Task<IActionResult> Index(int pagenr = 0, string? search = null, bool includePets = false)
        {
            var vm = new FriendsListViewModel
            {
                ThisPageNr = pagenr,
                SearchFilter = search,
                IncludePets = includePets
            };

            await LoadFriends(vm);
            ViewData["Title"] = "List friends";
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Index(FriendsListViewModel vm)
        {
            vm.ThisPageNr = 0; 
            await LoadFriends(vm);
            return View(vm);
        }

        private async Task LoadFriends(FriendsListViewModel vm)
        {
            var resp = await _friendsService.ReadFriendsAsync(vm.UseSeeds, false, vm.SearchFilter, vm.ThisPageNr, vm.PageSize);
            vm.Friends = resp.PageItems;
            vm.NrOfGroups = resp.DbItemsCount;

            UpdatePagination(vm);
        }

        public async Task<IActionResult> Details(Guid id)
        {
            var vm = new ViewFriendViewModel();
            
            var friendResp = await _friendsService.ReadFriendAsync(id, false);
            if (friendResp.Item == null) return NotFound();
            vm.Friend = friendResp.Item;

            if (vm.Friend.Address != null)
            {
                var addrResp = await _addressesService.ReadAddressAsync(vm.Friend.Address.AddressId, false);
                vm.Address = addrResp.Item;
            }

            vm.Pets = new List<IPet>();
            foreach (var pet in vm.Friend.Pets)
            {
                var petItem = (await _petsService.ReadPetAsync(pet.PetId, false)).Item;
                if (petItem != null) vm.Pets.Add(petItem);
            }

            vm.Quotes = new List<IQuote>();
            foreach (var quote in vm.Friend.Quotes)
            {
                var quoteItem = (await _quotesService.ReadQuoteAsync(quote.QuoteId, false)).Item;
                if (quoteItem != null) vm.Quotes.Add(quoteItem);
            }

            return View(vm);
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var fr = await _friendsService.ReadFriendAsync(id, false);
            var vm = new EditFriendViewModel
            {
                FriendInput = new EditFriendViewModel.FriendVM(fr.Item)
            };

            if (vm.FriendInput.Address == null)
            {
                vm.FriendInput.Address = new EditFriendViewModel.AddressVM();
            }

            return View(vm);
        }


        [HttpPost]
        public async Task<IActionResult> Save(EditFriendViewModel vm)
        {
            string[] keys =
            {
                "FriendInput.FirstName", "FriendInput.LastName",
                "FriendInput.Email", "FriendInput.Birthday",
                "FriendInput.Address.StreetAddress",
                "FriendInput.Address.ZipCode",
                "FriendInput.Address.City",
                "FriendInput.Address.Country"
            };

            if (!ModelState.IsValidPartially(out ModelValidationResult validationResult, keys))
            {
                vm.ValidationResult = validationResult;
                return View("Edit", vm);
            }

            var friend = (await _friendsService.ReadFriendAsync(vm.FriendInput.FriendId, false)).Item;
            if (friend == null)
                return NotFound();

            vm.FriendInput.UpdateModel(friend);

            var addressId = await SaveAddress(friend, vm);

            var dto = new FriendCuDto(friend)
            {
                AddressId = addressId
            };

            await _friendsService.UpdateFriendAsync(dto);

            return RedirectToAction("Details", new { id = friend.FriendId });
        }

        [HttpPost]
        public async Task<IActionResult> DeletePet(Guid petId, Guid friendId)
        {
            if (petId == Guid.Empty)
                return RedirectToAction("Edit", new { id = friendId });

            await _petsService.DeletePetAsync(petId);

            return RedirectToAction("Details", new { id = friendId });
        }


        [HttpPost]
        public async Task<IActionResult> RemoveQuote(Guid quoteId, Guid friendId)
        {
            if (quoteId == Guid.Empty || friendId == Guid.Empty)
                return RedirectToAction("Edit", new { id = friendId });

            var quote = (await _quotesService.ReadQuoteAsync(quoteId, false)).Item;

            var remainingFriends = quote.Friends.Where(f => f.FriendId != friendId).Select(f => f.FriendId).ToList();

            await _quotesService.UpdateQuoteAsync(new QuoteCuDto(quote)
            {
                FriendsId = remainingFriends
            });

            return RedirectToAction("Details", new { id = friendId });
        }

        private async Task<Guid> SaveAddress(IFriend friend, EditFriendViewModel vm)
        {
            if (friend.Address != null)
            {
                var addressResp = await _addressesService.ReadAddressAsync(friend.Address.AddressId, false);

                if (addressResp.Item.Friends.Count > 1 && !AddressesAreEqual(friend.Address, vm.FriendInput.Address))
                {
                    var createDto = vm.FriendInput.Address.CreateCUdto();
                    var res = await _addressesService.CreateAddressAsync(createDto);

                    if (res?.Item == null || res.Item.AddressId == Guid.Empty)
                        throw new InvalidOperationException("Failed to create address");

                    return res.Item.AddressId;
                }
                else
                {
                    if (!AddressesAreEqual(friend.Address, vm.FriendInput.Address))
                    {
                        vm.FriendInput.Address.UpdateModel(friend.Address);
                        await _addressesService.UpdateAddressAsync(new AddressCuDto(friend.Address));
                    }

                    return friend.Address.AddressId;
                }
            }

            var dto2 = vm.FriendInput.Address.CreateCUdto();
            var res2 = await _addressesService.CreateAddressAsync(dto2);

            if (res2?.Item == null || res2.Item.AddressId == Guid.Empty)
                throw new InvalidOperationException("Failed to create address");

            return res2.Item.AddressId;
        }


        private bool AddressesAreEqual(IAddress a, EditFriendViewModel.AddressVM b)
        {
            return a.StreetAddress == b.StreetAddress &&
                a.City == b.City &&
                a.Country == b.Country &&
                a.ZipCode == b.ZipCode;
        }

        private void UpdatePagination(FriendsListViewModel vm)
        {
            vm.NrOfPages = (int)Math.Ceiling((double)vm.NrOfGroups / vm.PageSize);
            vm.PrevPageNr = Math.Max(0, vm.ThisPageNr - 1);
            vm.NextPageNr = Math.Min(vm.NrOfPages - 1, vm.ThisPageNr + 1);
            vm.NrVisiblePages = Math.Min(10, vm.NrOfPages);
        }
    }
}
