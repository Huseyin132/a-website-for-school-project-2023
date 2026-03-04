using AllOkulSite;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AllOkulSite
{
    public class Randevu : IRandevu, IEntity
    {
        [Key,Required]
        public int Id { get; set; }
        [Required]
        public DateTime TalepOlusturulmaTarihi { get; set; }
        [Required]
        public DateTime Tarih {get;set;}
        [Required]
        public int OgrenciId {get;set;}
        
        [Required]
        public bool Onaylandi {get;set;}
        public string Yazi {get;set;}
        public int OgretmenId {get;set;}
        public int IdareciId { get; set; }

    }
    public class RandevuBosSaatler : IEntity
    {
        [Key, Required]
        public int Id { get; set; }
        [Required]
        public DateTime Tarih { get; set; }
        public int OgretmenId { get; set; }
        public int IdareciId { get; set; }
    }
}
