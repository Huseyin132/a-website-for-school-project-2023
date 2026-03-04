using AllOkulSite;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AllOkulSite
{
    public class Deneme : IEntity
    {
        [Key, Required]
        public int Id { get; set; }
        [Required] public string YayinEvi { get; set; }
        [Required] public string Name { get; set; }

        [Required] public DateTime Tarih { get; set; }
        [Required] public string OkulAdi { get; set; }
        [Required] public string SinavTürü { get; set; }
         public string Metin { get; set; }
    }

    public class DenemeBolum : IEntity
    {
       [Required] public int Id { get; set; }
       [Required] public int DersBolumuId { get; set; }
       [Required] public string DersBolumuName{ get; set; }
       [Required] public int DenemeId { get; set; }
    }
}
