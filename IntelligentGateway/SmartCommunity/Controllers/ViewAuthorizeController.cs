using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IntelligentGateway.SmartCommunity.Controllers
{
    public class ViewAuthorizeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
