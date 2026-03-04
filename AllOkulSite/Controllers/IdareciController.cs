
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace AllOkulSite
{
    public class IdareciController : Controller
    {
        public IActionResult Index()
        {
            return View("IdareciAnaSayfa");
        }
        public IActionResult IdareciIslem()
        {
            return View();
        }
        [HttpPost]
        public IActionResult IdareciIslem(
            string Name, string Password, string email,
            string TelefonNo)
        {
            EfDal<UserBase> efuserbase = new EfDal<UserBase>();
            var kontrol = efuserbase.GetList(x => x.Name == Name).FirstOrDefault();
            int sonuc = 0;
            if (kontrol == null)
            {
                efuserbase.Add(new UserBase
                {
                    Email = email,
                    Name = Name,
                    Password = Password,
                    TelefonNo = TelefonNo,
                    KullaniciTuru = KullaniciTuru.Idareci,
                    OkulIleIlişkisiKesildi = false
                });
                sonuc++;
            }

            return View(sonuc);
        }




        public IActionResult OgrenciIslem()
        {
            return View();
        }
        [HttpPost]
        public IActionResult OgrenciIslem(
            string Name, string Password, string email,
            string TelefonNo, string Sinifi, string Subesi,
            int OgrenciNo, int YaramazlikPuani)
        {
            EfDal<UserBase> efuserBase = new EfDal<UserBase>();
            var kontrol = efuserBase.GetList(x => x.Name == Name).FirstOrDefault();
            int sonuc = 0;
            if (kontrol == null)
            {
                efuserBase.Add(new UserBase
                {
                    Name = Name,
                    Password = Password,
                    Email = email,
                    TelefonNo = TelefonNo,
                    KullaniciTuru =
                KullaniciTuru.Ogrenci,
                    OkulIleIlişkisiKesildi = false

                });
                EfDal<Ogrenci> ef = new EfDal<Ogrenci>();
                var a = efuserBase.GetList(x => x.Name == Name).FirstOrDefault();
                ef.Add(new Ogrenci { UserBaseId = a.Id, OgrenciNo = OgrenciNo, Sinifi = Sinifi, Subesi = Subesi, YaramazlikPuani = YaramazlikPuani });
                sonuc++;
            }


            return View(sonuc);
        }


        public IActionResult OgretmenIslem(
            string Name, string Password, string email,
            string TelefonNo,string Bolum)
        {
            EfDal<UserBase> efuserBase = new EfDal<UserBase>();
            var kontrol = efuserBase.GetList(x => x.Name == Name).FirstOrDefault();
            int sonuc = 0;
            if (kontrol == null)
            {
                efuserBase.Add(new UserBase
                {
                    Name = Name,
                    Password = Password,
                    Email = email,
                    TelefonNo = TelefonNo,
                    KullaniciTuru =
                KullaniciTuru.Ogretmen,
                    OkulIleIlişkisiKesildi = false

                });
                EfDal<Ogretmen> ef = new EfDal<Ogretmen>();
                var a = efuserBase.GetList(x => x.Name == Name).FirstOrDefault();
                ef.Add(new Ogretmen { UserBaseId = a.Id,DersBolumu=Bolum });
                sonuc++;
            }

            return View(sonuc);
        }






        public IActionResult IdareciAnaSayfa()
        {
            return View();
        }

    }
}
