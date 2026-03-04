
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AllOkulSite
{
    public class Program
    {
        public static void Main(string[] args)
        {
            EfDal<Ogrenci> efDal = new EfDal<Ogrenci>();
            efDal.Add(new Ogrenci { UserBaseId = 0 , OgrenciNo=2103, Sinifi="11", Subesi="c" , YaramazlikPuani=0});
            var a = efDal.GetAll();
            CreateHostBuilder(args).Build().Run();

           


        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                });
    }
}
