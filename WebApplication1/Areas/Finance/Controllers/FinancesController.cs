using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Areas.Finance.Controllers
{
    public class FinancesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
