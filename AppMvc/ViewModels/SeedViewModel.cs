using System.ComponentModel.DataAnnotations;

namespace AppMvc.ViewModels
{
    public class SeedViewModel
    {
        public int NrOfGroups { get; set; }

        [Display(Name = "Number of items")] 
        [Required(ErrorMessage = "You must enter nr of items to seed")]
        public int NrOfItemsToSeed { get; set; } = 100;

        public bool RemoveSeeds { get; set; } = true;
    }
}
