using AllOkulSite;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AllOkulSite
{
    public class Odev : IEntity
    {
        [Key, Required] public int Id { get; set; }
        [Required] public string DersBolumu { get; set; }
        [Required] public string Metin { get; set; }

        [Required] public int OgretmenId { get; set; }
        [Required] public int OgrenciId { get; set; }
        [Required] public DateTime OdevVerilmeTarihi { get; set; }
        [Required] public DateTime Teslimtarihi { get; set; }
    }
}
