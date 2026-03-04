using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AllOkulSite
{
    public class Ogretmen: IEntity { 
        [Required] public string DersBolumu { get; set; }
        [Key][Required]        public int UserBaseId { get; set; }

    }
}
