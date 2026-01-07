using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HDSmartCommunity.Controllers
{
    public class ViewFloorParameterController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult DeviceIndex() {
            return View();
        }
    }
}
