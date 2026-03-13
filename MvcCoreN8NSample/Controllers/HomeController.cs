using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MvcCoreN8NSample.Models;
using MvcCoreN8NSample.Services;

namespace MvcCoreN8NSample.Controllers
{
    public class HomeController : Controller
    {
        private N8NService service;
        public HomeController(N8NService service)
        {
            this.service = service;
        }

        public IActionResult Index()
        {
            List<string> urlList = new List<string>();
            urlList.Add("https://www.riotgames.com/es");
            urlList.Add("https://www.marca.com/");
            urlList.Add("https://www.normacomics.com/");
            urlList.Add("https://www.wikidex.net/");
            ViewData["URLS"] = urlList;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Index(string paginaweb)
        {
            Response response = await this.service.Execute(paginaweb);
            List<string> urlList = new List<string>();
            urlList.Add("https://www.riotgames.com/es");
            urlList.Add("https://www.marca.com/");
            urlList.Add("https://www.normacomics.com/");
            urlList.Add("https://www.wikidex.net/");
            ViewData["URLS"] = urlList;
            return View(response.Imagenes);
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
