using System;
using System.Collections.Generic;
using System.Text;

namespace AllOkulSite
{
    public interface ISonuc
    {
        public int Id { get; set; }
        public DateTime YuklenmeTarihi { get; set; }
        public int OgrenciId { get; set; }
    }
}
