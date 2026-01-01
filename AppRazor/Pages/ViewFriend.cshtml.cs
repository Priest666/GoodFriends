using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

using Models.Interfaces;
using Services.Interfaces;

namespace AppRazor.Pages
{
	public class ViewFriendModel : PageModel
    {
        //Just like for WebApi
        readonly IFriendsService _friendsService = null;
        readonly IAddressesService _addressesService = null;
        readonly IPetsService _petsService = null;    
        readonly IQuotesService _quotesService = null;
        readonly ILogger<ViewFriendModel> _logger = null;

        public IFriend Friend { get; set; } 
        public IAddress Address { get; set; }
        public List<IPet> Pets { get; set; }
        public List<IQuote> Quotes { get; set;}

        public async Task<IActionResult> OnGet()
        {
            Guid _friendId = Guid.Parse(Request.Query["id"]);
            Friend = (await _friendsService.ReadFriendAsync(_friendId, false)).Item;
            if (Friend.Address != null)
            {
                Address = (await _addressesService.ReadAddressAsync(Friend.Address.AddressId, false)).Item;
            }
            else
            {
                Address = null; 
            }

            Pets = new List<IPet>();
            foreach (var pet in Friend.Pets)
            {
                var petItem = (await _petsService.ReadPetAsync(pet.PetId, false)).Item;
                if (petItem != null)
                {
                    Pets.Add(petItem);
                }
            }

            Quotes = new List<IQuote>();    
            foreach (var quote in Friend.Quotes)
            {
                var quoteItem = (await _quotesService.ReadQuoteAsync(quote.QuoteId, false)).Item;
                if (quoteItem != null)
                {
                    Quotes.Add(quoteItem);
                }
            }

            return Page();
        }

        //Inject services just like in WebApi
        public ViewFriendModel(IFriendsService friendsService, IAddressesService addressesService, IPetsService petsService, IQuotesService quotesService, ILogger<ViewFriendModel> logger)
        {
            _friendsService = friendsService;
            _addressesService = addressesService;
            _petsService = petsService;
            _quotesService = quotesService;
            _logger = logger;
        }
    }
}
