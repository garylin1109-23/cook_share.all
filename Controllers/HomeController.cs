using System;
using System.Diagnostics;
using System.Linq;
using System.Collections.Generic;
using cook_share.Models;
using Microsoft.AspNetCore.Mvc;

namespace cook_share.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            // 將請求重定向到 RecipeController 的 Index 動作
            return RedirectToAction("Index", "Recipe");
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}





