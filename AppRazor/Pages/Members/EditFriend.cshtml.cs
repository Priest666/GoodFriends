using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AppRazor.SeidoHelpers;
using Newtonsoft.Json;
using Services.Interfaces;
using Models.DTO;
using Models.Interfaces;

namespace AppRazor.Pages
{
    public class EditFriendModel : PageModel
    {
        readonly IFriendsService _friendsService = null;
        readonly IAddressesService _addressesService = null;
        readonly IPetsService _petsService = null;    
        readonly IQuotesService _quotesService = null;
        readonly ILogger<EditFriendModel> _logger = null;

        public ModelValidationResult ValidationResult { get; set; } = new ModelValidationResult(false, null, null);

        [BindProperty]
        public string PageHeader { get; set; }

        [BindProperty]
        public FriendIM FriendInput { get; set; }

        public async Task<IActionResult> OnGet()
        {
            if (Guid.TryParse(Request.Query["id"], out Guid _friendId))
            {
                var fr = await _friendsService.ReadFriendAsync(_friendId, false);

                FriendInput = new FriendIM(fr.Item);
                PageHeader = "Edit details of a friend";
            }

            return Page();
        }

        public async Task<IActionResult> OnPostSave()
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
                ValidationResult = validationResult;
                return Page();
            }

            var friendResponse = await _friendsService.ReadFriendAsync(FriendInput.FriendId, false);
            var friend = friendResponse.Item;

            Guid addressId = await SaveAddress(friend);

            FriendInput.UpdateModel(friend);

            var friendDto = new FriendCuDto(friend)
            {
                AddressId = addressId
            };

            await _friendsService.UpdateFriendAsync(friendDto);

            return Redirect($"~/ViewFriend?id={FriendInput.FriendId}");
        }

        private async Task<Guid> SaveAddress(IFriend friend)
        {
            if (friend.Address != null)
            {
                var address = await _addressesService.ReadAddressAsync(friend.Address.AddressId, false);
                
                if (address.Item.Friends.Count > 1 && !AddressesAreEqual(friend.Address, FriendInput.Address))
                {
                    var newAddressDto = FriendInput.Address.CreateCUdto();
                    var response = await _addressesService.CreateAddressAsync(newAddressDto);

                    if (response?.Item == null || response.Item.AddressId == Guid.Empty)
                    {
                        throw new InvalidOperationException("Failed to create a new address.");
                    }

                    return response.Item.AddressId;
                }

                else
                {
                    if (!AddressesAreEqual(friend.Address, FriendInput.Address))
                    {
                        FriendInput.Address.UpdateModel(friend.Address);
                        await _addressesService.UpdateAddressAsync(new AddressCuDto(friend.Address));
                    }
                    return friend.Address.AddressId;
                }
            }    

            var newAddressDto2 = FriendInput.Address.CreateCUdto();
            var response2 = await _addressesService.CreateAddressAsync(newAddressDto2);

            if (response2?.Item?.AddressId == null || response2.Item.AddressId == Guid.Empty)
            {
                throw new InvalidOperationException("Failed to create a new address.");
            }

            return response2.Item.AddressId;
        }

        private bool AddressesAreEqual(IAddress a, AddressIM b)
        {
            return a.StreetAddress == b.StreetAddress && a.City == b.City && a.Country == b.Country && a.ZipCode == b.ZipCode;
        }

        public async Task<IActionResult> OnPostDeletePet(Guid petId)
        {
            if (petId == Guid.Empty)
                return Page();

            await _petsService.DeletePetAsync(petId);

            var fr = await _friendsService.ReadFriendAsync(FriendInput.FriendId, false);
            FriendInput = new FriendIM(fr.Item);

            return Redirect($"~/ViewFriend?id={FriendInput.FriendId}");
        }
        
        public async Task<IActionResult> OnPostRemoveQuote(Guid quoteId)
        {
            if (quoteId == Guid.Empty || FriendInput.FriendId == Guid.Empty)
                return Page();

            var quoteResponse = await _quotesService.ReadQuoteAsync(quoteId, false);
            var quote = quoteResponse.Item;

            var remainingFriendsIds = quote.Friends.Where(f => f.FriendId != FriendInput.FriendId).Select(f => f.FriendId).ToList();

            var quoteDto = new QuoteCuDto(quote)
            {
                FriendsId = remainingFriendsIds
            };

            await _quotesService.UpdateQuoteAsync(quoteDto);

            var fr = await _friendsService.ReadFriendAsync(FriendInput.FriendId, false);
            FriendInput = new FriendIM(fr.Item);

            return Redirect($"~/ViewFriend?id={FriendInput.FriendId}");
        }


        public EditFriendModel(IFriendsService friendsService, IAddressesService addressesService, IPetsService petsService, IQuotesService quotesService, ILogger<EditFriendModel> logger)
        {
            _friendsService = friendsService;
            _addressesService = addressesService;
            _petsService = petsService;
            _quotesService = quotesService;
            _logger = logger;
        }

        public class FriendIM
        {
            public Guid FriendId {get; set;}

            [Required(ErrorMessage = "You must provide a first name")]
            public string FirstName { get; set; }

            [Required(ErrorMessage = "You must provide a last name")]
            public string LastName { get; set; }

            public string Email { get; set; }

            public DateTime? Birthday { get; set; }

            public AddressIM Address { get; set; } = new AddressIM();

            public List<PetIM> Pets { get; set; } = new List<PetIM>();

            public List<QuoteIM> Quotes { get; set; } = new List<QuoteIM>();

            public FriendIM()
            {
                
            }

            public FriendIM(IFriend model)
            {
                FriendId = model.FriendId; 
                FirstName = model.FirstName;
                LastName = model.LastName;
                Email = model.Email;
                Birthday = model.Birthday;

                Address = new AddressIM(model.Address);
                Pets = model.Pets?.Select(p => new PetIM(p)).ToList();
                Quotes = model.Quotes?.Select(q => new QuoteIM(q)).ToList();
            }

            public IFriend UpdateModel(IFriend model)
            {
                model.FirstName = this.FirstName;
                model.LastName = this.LastName;
                model.Email = this.Email;
                model.Birthday = this.Birthday;
                return model;
            }
        }

        public class AddressIM
        {
            public Guid AddressId { get; set; }

            [Required(ErrorMessage = "You must provide an address")]
            public string StreetAddress { get; set; }

            [Range (10000, 100000, ErrorMessage = "You must provide a number between 10000 and 100000")]
            public int ZipCode { get; set; }

            [Required(ErrorMessage = "You must provide a city")]
            public string City { get; set; }

            [Required(ErrorMessage = "You must provide a country")]
            public string Country { get; set; }

            public AddressIM()
            {
                
            }

            public AddressIM(IAddress model)
            {
                if (model == null) 
                    return; 
                
                AddressId = model.AddressId;
                StreetAddress = model.StreetAddress;
                City = model.City;
                Country = model.Country;
                ZipCode = model.ZipCode;
            }

            public IAddress UpdateModel(IAddress model)
            {
                model.StreetAddress = this.StreetAddress;
                model.City = this.City;
                model.Country = this.Country;
                model.ZipCode = this.ZipCode;
                return model;
            }

            public AddressCuDto CreateCUdto() => new AddressCuDto()
            {
                AddressId = null,
                StreetAddress = this.StreetAddress,
                City = this.City,
                Country = this.Country,
                ZipCode = this.ZipCode,
            };
        }

        public class PetIM
        {
            public Guid PetId { get; set; }
            public string Name { get; set; }
            public AnimalKind Kind { get; set; }
            public AnimalMood Mood { get; set; }
            public PetIM(){}

            public PetIM(IPet model)
            {
                PetId = model.PetId;
                Name = model.Name;
                Kind = model.Kind;
                Mood = model.Mood;
            }
        }   

        public class QuoteIM
        {
            public Guid QuoteId { get; set; }
            public string QuoteText { get; set; }
            public string Author { get; set; }
            public QuoteIM(){}

            public QuoteIM(IQuote model)
            {
                QuoteId = model.QuoteId;
                QuoteText = model.QuoteText;
                Author = model.Author;
            }
        }
    }
}
