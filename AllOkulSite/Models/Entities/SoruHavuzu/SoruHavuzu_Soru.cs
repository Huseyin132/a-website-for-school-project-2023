using AllOkulSite;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AllOkulSite
{
    public class SoruHavuzu_Soru : IEntity
    {

        [Key,Required]public int Id { get; set; }
        [Required]public int GonderenOgrenciId { get; set; }
        [Required]public string Sinif { get; set; }
        [Required]
        public DateTime GonderildigiTarih { get; set; }
        public string FotografYolu { get; set; }
        public string Metin { get; set; }

        public string TestKitapAdi { get; set; }
        public string SorununSayfasi { get; set; }
        public string SorununNo { get; set; }


    }
}
