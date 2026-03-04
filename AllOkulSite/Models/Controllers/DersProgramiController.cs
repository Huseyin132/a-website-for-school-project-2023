using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace AllOkulSite.Controllers
{
    [Route("api/[controller]/[Action]")]
    [ApiController]
    public class DersProgramiController : ControllerBase
    {
        private readonly Idal<DersProgrami> _serviceDal = new EfDersProgramiDal();


        [HttpPost]
        public DersProgrami MakeADersProgrami(int OgrenciId,int AralıksızCalısma, int Mola, int TopCalısma, string dersBolumleriAdları, string ÖnemlidersBolumleriAdları)
        {
            //Matematik =mat                                      pazartesi           salı
            string parça = "500dkTopCalısma,40dkDers,10dkMola|1.matematik,2.türkçe  |  ";
            int deger = AralıksızCalısma + Mola; int a = 0;

            string kayıt0 = $"{TopCalısma},{AralıksızCalısma},{Mola}";
            string[] listdersler = dersBolumleriAdları.Split(',');
            string[] listOnenlidersler = ÖnemlidersBolumleriAdları.Split(',');
            bool Önemliler = false;

            decimal b = (decimal)TopCalısma / (decimal)deger;
            int günlükderssayısı = (int)Math.Ceiling(b);
            for (int c = 0; c < 7; c++)
            {
                kayıt0 += "|";

                for (int i = 0; i <= günlükderssayısı; i++)
                {
                    if (Önemliler)
                    {
                        if (a == listOnenlidersler.Length)
                        {
                            a = 0;
                            Önemliler = false;
                        }
                        else
                        {
                            kayıt0 += $"{a}.{listOnenlidersler[a]},";
                            a++;
                        }
                    }
                    else
                    {
                        if (a == listdersler.Length)
                        {
                            a = 0;
                            Önemliler=true;
                        }
                        else
                        {
                            kayıt0 += $"{a}.{listdersler[a]},";
                            a++;
                        }
                       
                    }

                }
                
            }

            _serviceDal.Add(new DersProgrami { Kayit = kayıt0 ,OgrenciId= OgrenciId });

            return new DersProgrami { Kayit=kayıt0, OgrenciId = OgrenciId };
        }

        [HttpPost]
        public IEnumerable<DersProgrami> GetAll()
        {
            return _serviceDal.GetAll();
        }
        [HttpPost]
        public void Add(DersProgrami Entity)
        {
            _serviceDal.Add(Entity);
        }
        [HttpDelete("{entity}")]
        public void Delete(DersProgrami entity)
        {
            _serviceDal.Delete(entity);
        }
        [HttpPut("{entity}")]
        public void Update(DersProgrami e)
        {
            _serviceDal.Update(e);
        }

        [HttpPost]
        //[Route("/api/[controller]/GetbyId/{id}")]
        public IEnumerable<DersProgrami> GetbyId(int id)
        {
            System.Linq.Expressions.Expression<Func<DersProgrami, bool>> filter = x => x.Id == id;
            return _serviceDal.GetList(filter);
        }
        [HttpPost]
        //[Route("/api/[controller]/GetbyOgranciId/{id}")]
        public IEnumerable<DersProgrami> GetbyOgranciId(int id)
        {
            System.Linq.Expressions.Expression<Func<DersProgrami, bool>> filter = x => x.OgrenciId == id;
            return _serviceDal.GetList(filter);
        }
    }
}
