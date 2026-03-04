using AllOkulSite;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AllOkulSite
{

    public class DenemeCevapForm : IEntity
    {
        [Required]
        public int DenemeId { get; set; }

        [Required] public string Kitapcik { get; set; }
       
        [Key, Required]
        public int Id { get; set; }
        [Required]
        public string CevapFormu { get; set; }


        //public string BolumlereGorecevapFormu { get; set; } //  (BolumId):(BolumAdı):ABCCDEEEAAAABDECBADEC/(BolumId):(BolumAdı)AABCDAEDCBADDE 

        //public string MatematikKonuFormu { get; set; }  // 1.265,cümlede anlam/ 2.69,sıfat ...
        //public string TurkceKonuFormu { get; set; }//      id'si adı 
        //public string SosyalKonuFormu { get; set; }
        //public string FenKonuFormu { get; set; }
    }
    public class BolumlereGoreCevapFormu : IEntity
    {
        public int DenemeCevapFormId { get; set; }
        public int BolumId { get; set; }
        public string BolumAdi { get; set; }
        public string OptikFormCevaplar { get; set; }// ABCDEADE  şeklinde yapılan alan
    }
}
