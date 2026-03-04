using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AllOkulSite
{
    public class Ogrenci: IEntity
    {
        [Required]public string Sinifi { get; set; }
        [Required]public string Subesi { get; set; }
        [Required]public int OgrenciNo { get; set; }
        [Required] public int YaramazlikPuani { get; set; }
        //                                                                (tarih),(konuId),(konu adı),(basarı yüzdesi)
        //[Required] public string AylıkBasariDüzeyleri { get; set; } //  2020.06,2457,sıfat,%28/2021,15,cümlede anlam....

        [Key][Required]public int UserBaseId { get; set; }
    }
}
