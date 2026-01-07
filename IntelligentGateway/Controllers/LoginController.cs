using Microsoft.AspNetCore.Mvc;

namespace IntelligentGateway.Controllers
{
    public class LoginController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
