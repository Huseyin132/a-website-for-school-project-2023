using AllOkulSite;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AllOkulSite
{
    public class DersBolumu:IEntity
    {
        [Key,Required] public int Id { get; set; }
        [Required] public string Bolum { get; set; }
        [Required] public string Sinif { get; set; }// tyt ve ayt dahil
    }
}
