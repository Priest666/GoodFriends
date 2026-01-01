using Models.Interfaces;

namespace AppMvc.ViewModels
{
    public class FriendsListViewModel
    {
        public bool UseSeeds { get; set; } = true;
        public bool IncludePets { get; set; } = false;
        public string? SearchFilter { get; set; }

        public List<IFriend> Friends { get; set; }
        public int NrOfGroups { get; set; }

        public int PageSize { get; set; } = 10;
        public int ThisPageNr { get; set; } = 0;
        public int PrevPageNr { get; set; }
        public int NextPageNr { get; set; }
        public int NrVisiblePages { get; set; }
        public int NrOfPages { get; set; }
    }
}
