
using AllOkulSite.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace AllOkulSite.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }
        // giriş
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Index(string Name,string Password)
        {
            EfDal<UserBase> ef = new EfDal<UserBase>();
            var a = ef.GetList(x => x.Name == Name && Password == x.Password).FirstOrDefault() ;
            if (a.KullaniciTuru==KullaniciTuru.Idareci)
            {
                return View("IdareciAnaSayfa" ,"Idareci");
            }
            else if (a.KullaniciTuru==KullaniciTuru.Ogretmen)
            {
                return View("OgretmenAnaSayfa");
            }
            else if (a.KullaniciTuru==KullaniciTuru.Ogrenci)
            {
                return View("AnaSayfa");
            }
            return Index();
            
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
