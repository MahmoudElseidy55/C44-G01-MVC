using GymManagementBLL.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManegementPL.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly IAnaliticService analiticService;

        public HomeController(IAnaliticService analiticService)
        {
            this.analiticService = analiticService;
        }
        public ActionResult Index()
        {
            var Data = analiticService.GetAnaliticDate();
            return View(Data);
        }

        





    }
}
