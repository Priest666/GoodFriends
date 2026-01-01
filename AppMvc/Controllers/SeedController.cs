using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using AppMvc.ViewModels;

namespace AppMvc.Controllers
{
    public class SeedController : Controller
    {
        private readonly IAdminService _adminService;
        readonly ILogger<SeedController> _logger;

        public SeedController(IAdminService adminService, ILogger<SeedController> logger)
        {
            _adminService = adminService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var info = await _adminService.GuestInfoAsync();

            var vm = new SeedViewModel
            {
                NrOfGroups = info.Item.Db.NrSeededFriends + info.Item.Db.NrUnseededFriends
            };

            ViewData["Title"] = "Seed";
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(SeedViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            if (vm.RemoveSeeds)
            {
                await _adminService.RemoveSeedAsync(true);
                await _adminService.RemoveSeedAsync(false);
            }

            await _adminService.SeedAsync(vm.NrOfItemsToSeed);

            return RedirectToAction("Index", "Friends");
        }
    }
}
