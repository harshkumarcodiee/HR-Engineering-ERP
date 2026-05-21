using Microsoft.AspNetCore.Mvc;

namespace HREngineeringERP.Controllers
{
    public class PaymentsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
