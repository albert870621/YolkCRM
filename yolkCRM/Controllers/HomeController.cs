using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using yolkCRM.Models;

namespace yolkCRM.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View(new DynamicTableViewModel());
        }

        public IActionResult AccountManagement()
        {
            return View("~/Views/Private/AccountManage.cshtml", new DynamicTableViewModel { UserRole = "Admin" });
        }

        public IActionResult ExchangeAccount()
        {
            return View();
        }

        //[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        //public IActionResult Error()
        //{
        //    return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        //}

        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }

        public IActionResult Create()
        {
            return View();
        }

        public IActionResult Edit(string id)
        {
            ViewBag.id = id;
            return View();
        }

        public IActionResult EditExchange(string id)
        {
            ViewBag.id = id;
            return View();
        }

        public IActionResult CreateExchange()
        {
            return View();
        }
    }
}
