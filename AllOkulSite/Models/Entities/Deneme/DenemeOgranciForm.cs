using AllOkulSite;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;

namespace AllOkulSite
{

    public class DenemeOgranciForm : IEntity
    {
        [Required] public int DenemeId { get; set; }

        [Key, Required]
        public int Id { get; set; }


        [Required] public int OgrenciId { get; set; }

        [Required] public string Kitapcik { get; set; }
        [Required] public string CevapFormu { get; set; }

        public int Dogrusay { get; set; }
        public int Yanlissay { get; set; }
        public int Bossay { get; set; }
        public float Net { get { return ((float)Dogrusay - (float)Yanlissay / (float)4); } }
        public int ToplamSorusay { get { return (Dogrusay + Yanlissay + Bossay); } }


        //// (BolumId):(BolumAdı):ABCCDEEEAAAABDECBADEC:(Dogrusay):(Yanlissay):(Bossay)/(BolumId):(BolumAdı)AABCDAEDCBADDE   gibi
        ////    0           1           2                       3      4           5
        //public string BolumlereGorecevapFormu
        //{
        //    get { return BolumlereGorecevapFormu; }
        //    set
        //    {
        //        ////   EfDal<CevapForm> efDal = new EfDal<CevapForm>();
        //        ////   var cevapAnahtari = efDal.GetList(x => x.Kitapcik == Kitapcik && x.DenemeId == DenemeId).FirstOrDefault();

        //        ////var a=   cevapAnahtari.BolumlereGorecevapFormu.Split('/');
        //        //var b = BolumlereGorecevapFormu.Split("/");
        //        //List<List<string>> list = new List<List<string>>();
        //        //Dogrusay = 0;
        //        //Yanlissay = 0;
        //        //Bossay = 0;
        //        //for (int i = 0; i < b.Length; i++)
        //        //{
        //        //    var a1 = b[i].Split(':');
        //        //    int Id = Convert.ToInt32(a1[0]);
        //        //    string ad = a1[1];
        //        //    int dogrusay = Convert.ToInt32(a1[3]);
        //        //    int yanlissay = Convert.ToInt32(a1[4]);
        //        //    int bossay = Convert.ToInt32(a1[5]);
        //        //    BolumlerinDegerleri.Add(new AllOkulSite.BolumlereGorecevapFormu { BolumId = Id, BolumAdi = ad, Dogrusay = dogrusay, Yanlissay = yanlissay, Bossay = bossay });

        //        //    Dogrusay += dogrusay;
        //        //    Yanlissay += yanlissay;
        //        //    Bossay += bossay;
        //        //}
        //    }
        //}

        ////public List<BolumlereGorecevapFormu> BolumlerinDegerleri { get
        ////    {  //var a=   cevapAnahtari.BolumlereGorecevapFormu.Split('/');
        ////        var b = BolumlereGorecevapFormu.Split("/");
        ////        List<List<string>> list = new List<List<string>>();
        ////        Dogrusay = 0;
        ////        Yanlissay = 0;
        ////        Bossay = 0;
        ////        for (int i = 0; i < b.Length; i++)
        ////        {
        ////            var a1 = b[i].Split(':');
        ////            int Id = Convert.ToInt32(a1[0]);
        ////            string ad = a1[1];
        ////            int dogrusay = Convert.ToInt32(a1[3]);
        ////            int yanlissay = Convert.ToInt32(a1[4]);
        ////            int bossay = Convert.ToInt32(a1[5]);
        ////            BolumlerinDegerleri.Add(new AllOkulSite.BolumlereGorecevapFormu { BolumId = Id, BolumAdi = ad, Dogrusay = dogrusay, Yanlissay = yanlissay, Bossay = bossay });

        ////            Dogrusay += dogrusay;
        ////            Yanlissay += yanlissay;
        ////            Bossay += bossay;
        ////        }
        ////        return BolumlerinDegerleri;
        ////    } set { } }


        //public string MatematikKonuFormu
        //{
        //    get { return MatematikKonuFormu; }
        //    set
        //    {
        //        //var d = value.Split('/');
        //        //foreach (var a in d)
        //        //{
        //        //    var dizayn = a.Split(',');
        //        //    KonularinaGoreSorularMat.Add(new DenemeSoruCevabı {
        //        //        DenemeOgranciFormId = Id,
        //        //        KonuId = int.Parse(dizayn[0]), Konuadi = dizayn[1], Durum = dizayn[2] });
        //        //}
                
        //    }
        //}  //------------------------d-------------------                                           
        ////   ------------a--------
        //// 265,cümlede anlam,bos / 69,sıfat ...
        //public string TurkceKonuFormu
        //{
        //    get { return TurkceKonuFormu; }
        //    set
        //    {
        //    //    var d = value.Split('/');
        //    //    foreach (var a in d)
        //    //    {
        //    //        var dizayn = a.Split(',');
        //    //        KonularinaGoreSorularTurkce.Add(new DenemeSoruCevabı {
        //    //            DenemeOgranciFormId = Id,
        //    //            KonuId = int.Parse(dizayn[0]), Konuadi = dizayn[1], Durum = dizayn[2] });
        //    //    }

        //    }
        //}//      id'si adı durumu
        //public string SosyalKonuFormu
        //{
        //    get { return SosyalKonuFormu; }
        //    set
        //    {
        //        //var d = value.Split('/');
        //        //foreach (var a in d)
        //        //{
        //        //    var dizayn = a.Split(',');
        //        //    KonularinaGoreSorularSos.Add(new DenemeSoruCevabı {
        //        //        DenemeOgranciFormId=Id,
        //        //        KonuId = int.Parse(dizayn[0]), Konuadi = dizayn[1], Durum = dizayn[2] });
        //        //}

        //    }
        //}
        //public string FenKonuFormu
        //{
        //    get {  
        //        return FenKonuFormu; }
        //    set
        //    { 
        //        //var d = value.Split('/');
        //        //foreach (var a in d)
        //        //{
        //        //    var dizayn = a.Split(',');
        //        //    KonularinaGoreSorularFen.Add(new DenemeSoruCevabı {
        //        //        DenemeOgranciFormId = Id,
        //        //        KonuId = int.Parse(dizayn[0]), Konuadi = dizayn[1], Durum = dizayn[2] });
        //        //}

        //    }
        //}
        
        ////public List<DenemeSoruCevabı> KonularinaGoreSorularMat { get
        ////    {
        ////        var d = MatematikKonuFormu.Split('/');
        ////        foreach (var a in d)
        ////        {
        ////            var dizayn = a.Split(',');
        ////            KonularinaGoreSorularMat.Add(new DenemeSoruCevabı
        ////            {
        ////                DenemeOgranciFormId = Id,
        ////                KonuId = int.Parse(dizayn[0]),
        ////                Konuadi = dizayn[1],
        ////                Durum = dizayn[2]
        ////            });
        ////        }
        ////        return KonularinaGoreSorularMat;    
        ////    } }
        ////public List<DenemeSoruCevabı> KonularinaGoreSorularTurkce { get
        ////    {
        ////        var d = TurkceKonuFormu.Split('/');
        ////        foreach (var a in d)
        ////        {
        ////            var dizayn = a.Split(',');
        ////            KonularinaGoreSorularTurkce.Add(new DenemeSoruCevabı {
        ////                DenemeOgranciFormId = Id,
        ////                KonuId = int.Parse(dizayn[0]), Konuadi = dizayn[1], Durum = dizayn[2] });
        ////        }return KonularinaGoreSorularTurkce;
        ////    }  }
        ////public List<DenemeSoruCevabı> KonularinaGoreSorularSos { get
        ////    {
        ////        var d = SosyalKonuFormu.Split('/');
        ////        foreach (var a in d)
        ////        {
        ////            var dizayn = a.Split(',');
        ////            KonularinaGoreSorularSos.Add(new DenemeSoruCevabı
        ////            {
        ////                DenemeOgranciFormId = Id,
        ////                KonuId = int.Parse(dizayn[0]),
        ////                Konuadi = dizayn[1],
        ////                Durum = dizayn[2]
        ////            });
        ////        }
        ////    return KonularinaGoreSorularSos;
        ////    }  }
        ////public List<DenemeSoruCevabı> KonularinaGoreSorularFen { get
        ////    {
        ////        var d = FenKonuFormu.Split('/');
        ////        foreach (var a in d)
        ////        {
        ////            var dizayn = a.Split(',');
        ////            KonularinaGoreSorularFen.Add(new DenemeSoruCevabı
        ////            {
        ////                DenemeOgranciFormId = Id,
        ////                KonuId = int.Parse(dizayn[0]),
        ////                Konuadi = dizayn[1],
        ////                Durum = dizayn[2]
        ////            });
        ////        }
        ////        return KonularinaGoreSorularFen;
        ////    }  }


        //// formların hepsini ayrı tablo olarak tut




    }

    public class BolumlereGoreOgrenciCevapFormu : IEntity
    {
        public int DenemeOgranciFormId { get; set; }
        public int BolumId { get; set; }
        public string BolumAdi { get; set; }
        public string OptikFormCevaplar { get; set; }// ABCDEADE  şeklinde yapılan alan
        public int Dogrusay { get; set; }
        public int Yanlissay { get; set; }
        public int Bossay { get; set; }
        public float Net { get { return ((float)Dogrusay - (float)Yanlissay / (float)4); } }
        public int ToplamSorusay { get { return (Dogrusay + Yanlissay + Bossay); } }
    }

}
