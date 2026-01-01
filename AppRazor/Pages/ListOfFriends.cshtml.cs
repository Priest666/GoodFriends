using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models.Interfaces;
using Services.Interfaces;

namespace AppRazor.Pages
{
    public class ListOfFriendsModel : PageModel
    {
        readonly IFriendsService _service;
        readonly ILogger<ListOfFriendsModel> _logger;

        [BindProperty(SupportsGet = true)]        
        public bool UseSeeds { get; set; } = true;

        [BindProperty]
        public bool IncludePets { get; set; } = false;

        [BindProperty]
        public string SearchFilter { get; set; } = null;

        public List<IFriend> Friends { get; set; }
        public int NrOfGroups { get; set; }

        public int NrOfPages { get; set; }
        public int PageSize { get; } = 10;
        public int ThisPageNr { get; set; } = 0;
        public int PrevPageNr { get; set; } = 0;
        public int NextPageNr { get; set; } = 0;
        public int NrVisiblePages { get; set; } = 0;

        public ListOfFriendsModel(IFriendsService service, ILogger<ListOfFriendsModel> logger)
        {
            _service = service;
            _logger = logger;
        }

        public async Task<IActionResult> OnGet()
        {
            if (int.TryParse(Request.Query["pagenr"], out int pagenr))
            {
                ThisPageNr = pagenr;
            }

            SearchFilter = Request.Query["search"];
            IncludePets = bool.TryParse(Request.Query["includePets"], out bool includePets) && includePets;
            var resp = await _service.ReadFriendsAsync(UseSeeds, false, SearchFilter, ThisPageNr, PageSize);
            Friends = resp.PageItems;
            NrOfGroups = resp.DbItemsCount;

            UpdatePagination(resp.DbItemsCount);
            return Page();
        }

        public async Task<IActionResult> OnPostSearch()
        {
            var resp = await _service.ReadFriendsAsync(UseSeeds, false, SearchFilter, ThisPageNr, PageSize);
            Friends = resp.PageItems;
            NrOfGroups = resp.DbItemsCount;

            UpdatePagination(resp.DbItemsCount);
            return Page();
        }

        private void UpdatePagination(int nrOfItems)
        {
            NrOfPages = (int)Math.Ceiling((double)nrOfItems / PageSize);
            PrevPageNr = Math.Max(0, ThisPageNr - 1);
            NextPageNr = Math.Min(NrOfPages - 1, ThisPageNr + 1);
            NrVisiblePages = Math.Min(10, NrOfPages);
        }
    }

}
