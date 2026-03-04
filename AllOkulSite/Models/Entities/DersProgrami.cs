using AllOkulSite;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AllOkulSite
{
    public class DersProgrami:IEntity
    {
        [Key,Required]
        public int Id { get; set; }
        [Required]
        public int OgrenciId { get; set; }
        public string Kayit { get; set; }
    }
}
