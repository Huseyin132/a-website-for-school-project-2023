using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.SqlServer;
using System.Collections.Generic;
using AllOkulSite;
//using AllOkulSite.Entities.Deneme;

namespace AllOkulSite
{
    public class DataContext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
            //NewDatabase                @"Server=(localdb)\MSSQLLocalDB;Database=OkulWebSitesiDatabase;Trusted_Connection=True");
            //            @"Data Source = (localdb)\\MSSQLLocalDB; Initial Catalog = OkulWebSitesiDatabase; Integrated Security = true;" );
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=OkulWebSitesiDatabase;Integrated Security=True");
        }
        
        public DbSet<UserBase> UserBases { get; set; }
        public DbSet<Ogrenci> Ogrencis { get; set; }
        public DbSet<Idareci> Idarecis { get; set; }
        public DbSet<Ogretmen> Ogretmens { get; set; }
        public DbSet<Veli> Velis { get; set; }
        
        public DbSet<Odev> odevs { get; set; }

        public DbSet<DersBolumu> DersBolumus  { get; set; }
        public DbSet<Konu> Konus  { get; set; }
        public DbSet<Randevu> Randevus  { get; set; }
        public DbSet<RandevuBosSaatler> RandevuBosSaatlers{ get; set; }
        public DbSet<TestSonucu> TestSonucus  { get; set; }
       
        public DbSet<SoruHavuzu_Cevap> SoruHavuzu_Cevaps { get; internal set; }
        public DbSet<SoruHavuzu_Soru> SoruHavuzu_Sorus { get; set; }

        public DbSet<DersProgrami> DersProgramis { get; set; }
       


        public DbSet<Deneme> Denemes { get; set; }
        public DbSet<DenemeCevapForm> DenemeCevapForms   { get; set; }
        public DbSet<DenemeOgranciForm> DenemeOgrenciForms  { get; set; }

       
        public DbSet<DenemeBolum> DenemeBolums   { get; set; }
        public DbSet<DenemeSoruCevabı> DenemeSoruCevabis { get; set; }
        public DbSet<DenemeSorusu> DenemeSorusus   { get; set; }


        
       
    }
}
