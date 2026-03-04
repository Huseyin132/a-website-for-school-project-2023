using AllOkulSite;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AllOkulSite
{
    public class UserBase : IUser, IEntity
    {
        [Key,Required]
        public int Id { get; set; }
        [Required]public string Name { get; set ; }
        [Required]public string Password { get; set; }
        public string Email { get; set; }
        public string TelefonNo { get; set; }
        [Required]public bool OkulIleIlişkisiKesildi { get; set; }

        public string KullaniciTuru { get; set; }
    }
    public static class  KullaniciTuru
    {
        public static string Ogretmen = "Ogretmen";
        public static string Ogrenci = "Ogrenci";
        public static string Idareci = "Idareci";
        public static string Veli = "Veli";
    }
}
