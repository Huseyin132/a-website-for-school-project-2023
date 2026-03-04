using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace AllOkulSite.Controllers
{
    [Route("api/[controller]/[Action]")]
    [ApiController]
    public class SoruHavuzu_SoruController : ControllerBase
    {
        private readonly Idal<SoruHavuzu_Soru> _serviceDal = new EfSoruHavuzu_SoruDal();


        [HttpPost]
        public IEnumerable<SoruHavuzu_Soru> GetAll()
        {
            return _serviceDal.GetAll();
        }
        [HttpPost]
        public void Add(SoruHavuzu_Soru Entity)
        {
            _serviceDal.Add(Entity);
        }
        [HttpDelete("{entity}")]
        public void Delete(SoruHavuzu_Soru entity)
        {
            _serviceDal.Delete(entity);
        }
        [HttpPut("{entity}")]
        public void Update(SoruHavuzu_Soru e)
        {
            _serviceDal.Update(e);
        }

        [HttpPost]
        //[Route("/api/[controller]/GetbyId/{id}")]
        public IEnumerable<SoruHavuzu_Soru> GetbyId(int id)
        {
            System.Linq.Expressions.Expression<Func<SoruHavuzu_Soru, bool>> filter = x => x.Id == id;
            return _serviceDal.GetList(filter);
        }

        [HttpPost]
        public IEnumerable<SoruHavuzu_Soru> GetbyDate(DateTime dt)
        {
            System.Linq.Expressions.Expression<Func<SoruHavuzu_Soru, bool>> filter = x => x.GonderildigiTarih == dt;
            return _serviceDal.GetList(filter);
        }


        [HttpPost]
        //[Route("/api/[controller]/GetbySoruNo/{SoruNo}")]
        public IEnumerable<SoruHavuzu_Soru> GetbySoruNo(string SoruNo)
        {
            System.Linq.Expressions.Expression<Func<SoruHavuzu_Soru, bool>> filter = x => x.SorununNo == SoruNo;
            return _serviceDal.GetList(filter);
        }

        [HttpPost]
        //[Route("/api/[controller]/GetbySoruSayfaNo/{SoruSayfaNo}")]
        public IEnumerable<SoruHavuzu_Soru> GetbySoruSayfaNo(string SoruSayfaNo)
        {
            System.Linq.Expressions.Expression<Func<SoruHavuzu_Soru, bool>> filter = x => x.SorununSayfasi == SoruSayfaNo;
            return _serviceDal.GetList(filter);
        }

        [HttpPost]
        //[Route("/api/[controller]/GetbySinif/{Sinif}")]
        public IEnumerable<SoruHavuzu_Soru> GetbySinif(string Sinif)
        {
            System.Linq.Expressions.Expression<Func<SoruHavuzu_Soru, bool>> filter = x => x.Sinif == Sinif;
            return _serviceDal.GetList(filter);
        }

        [HttpPost]
        //[Route("/api/[controller]/GetbyTestKitapAdi/{TestKitapAdi}")]
        public IEnumerable<SoruHavuzu_Soru> GetbyTestKitapAdi(string TestKitapAdi)
        {
            System.Linq.Expressions.Expression<Func<SoruHavuzu_Soru, bool>> filter = x => x.TestKitapAdi == TestKitapAdi;
            return _serviceDal.GetList(filter);
        }
    }
}
