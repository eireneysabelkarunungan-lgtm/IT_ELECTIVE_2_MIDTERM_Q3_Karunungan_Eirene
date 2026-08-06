using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MVC.Auth.Models;
using System.Diagnostics;
using System.Security.Claims;

namespace MVC.Auth.Controllers
{

    public class HomeController : Controller
    {

        [Authorize]
        public IActionResult Portfolio()
        {
            return View();
        }
        public IActionResult Index()
        {
            var user = HttpContext.User.Identity;

            //var country = HttpContext.User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.Country)?.Value;

            //if(country == "Philippines")
            //{
            //    return RedirectToAction("Privacy");
            //}

            ViewBag.WelcomeScript = $"Welcome, {user?.Name}!";
            return View();
        }

        public IActionResult Privacy()
        {
            var user = HttpContext.User.Identity;

            
            return View();
        }

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
