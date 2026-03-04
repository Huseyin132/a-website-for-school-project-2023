using Microsoft.AspNetCore.Mvc;
using AllOkulSite;
using System.Linq;
using System.Collections.Generic;

namespace AllOkulSite.Controllers
{
    public class DenemelerController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult DenemesayfaOgrenci(int Id)
        {
            
            return View(Id);
        }
        public IActionResult DenemesayfaOgretmen(UserBase user)
        {
            return View();
        }

        




    }
}
