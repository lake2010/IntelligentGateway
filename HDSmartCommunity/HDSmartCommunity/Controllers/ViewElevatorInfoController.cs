using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HDSmartCommunity.Controllers
{
    public class ViewElevatorInfoController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
