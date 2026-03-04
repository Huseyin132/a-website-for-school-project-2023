using AllOkulSite;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AllOkulSite
{
    public class SoruHavuzu_Cevap : IEntity
    {
        [Key,Required]public int Id { get; set; }
        [Required]public int CevaplayanOgrenciId { get; set; }
        [Required] public int SoruId { get; set; }

        [Required] public DateTime GonderildigiTarih { get; set; }

        public string Metin { get; set; }
        public string ResimYolu { get; set; }
    }
}
