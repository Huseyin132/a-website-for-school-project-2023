using AllOkulSite;
using System;
using System.Collections.Generic;
using System.Text;

namespace AllOkulSite
{
    public interface IRandevu
    {
        public DateTime Tarih { get; set; }
        public int OgrenciId { get; set; }
        public int Id { get; set; }
        public bool Onaylandi { get; set; }
        public string Yazi { get; set; }
        public int OgretmenId { get; set; }
    }
}
