using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AllOkulSite
{
     public class Idareci:IEntity
    {
        [Key]
        public int UserBaseId { get; set; }
        public string Bolum { get; set; }
        
    }
}
