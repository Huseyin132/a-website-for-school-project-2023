using AllOkulSite;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AllOkulSite
{
    public class TestSonucu: ISonuc, IEntity
    {
        [Key, Required]
        public int Id { get; set; }
        [Required]
        public DateTime YuklenmeTarihi { get; set; }
        [Required]
        public int OgrenciId { get; set; }
        [Required]
        public string Sinif { get; set; }
        public string OkulAdi { get; set; }

        [Required]
        public int DogruSay { get; set; }
        [Required]
        public int YanlisSay { get; set; }
        [Required]
        public int BosSay { get; set; }
       
        public int ToplamSoruSay { get { return DogruSay + YanlisSay + BosSay; }  }
        public string BasariYüzdesi { get { return ToplamSoruSay > 0 ? "%" + ((decimal)DogruSay * (decimal)100 / (decimal)ToplamSoruSay).ToString() : "Hata"; }   }

        [Required]
        public int TestKonusuId { get; set; }

        public int DenemeSonucuId { get; set; }

    }
}
