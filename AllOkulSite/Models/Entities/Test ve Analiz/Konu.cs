using AllOkulSite;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AllOkulSite
{
    public class Konu: IEntity
    {
        [Key,Required]
        public int Id { get; set; }
        [Required]
        public string konu { get; set; }
        [Required]
        public int DersBolumuId { get; set; }
    }
}
