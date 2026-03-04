using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AllOkulSite
{
    public class Veli: IEntity { 
        [Required]public string OgrenciIleIlişkisi { get; set; }
        [Required]public int OgrenciId { get; set; }
        [Required]public string Meslek { get; set; }
        [Key][Required] public int UserBaseId { get; set; }
       
    }
}
