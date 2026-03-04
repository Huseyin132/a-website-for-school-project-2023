using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace AllOkulSite.Controllers
{
    [Route("api/[controller]/[Action]")]
    [ApiController]
    public class SoruHavuzu_CevapController : ControllerBase
    {
        private readonly Idal<SoruHavuzu_Cevap> _serviceDal = new EfSoruHavuzu_CevapDal();


        [HttpPost]
        public IEnumerable<SoruHavuzu_Cevap> GetAll()
        {
            return _serviceDal.GetAll();
        }
        [HttpPost]
        public void Add(SoruHavuzu_Cevap Entity)
        {
            _serviceDal.Add(Entity);
        }
        [HttpDelete("{entity}")]
        public void Delete(SoruHavuzu_Cevap entity)
        {
            _serviceDal.Delete(entity);
        }
        [HttpPut("{entity}")]
        public void Update(SoruHavuzu_Cevap e)
        {
            _serviceDal.Update(e);
        }

        [HttpPost]
        //[Route("/api/[controller]/GetbyId/{id}")]
        public IEnumerable<SoruHavuzu_Cevap> GetbyId(int id)
        {
            System.Linq.Expressions.Expression<Func<SoruHavuzu_Cevap, bool>> filter = x => x.Id == id;
            return _serviceDal.GetList(filter);
        }



        [HttpPost]
        //[Route("/api/[controller]/GetbySoruId/{SoruId}")]
        public IEnumerable<SoruHavuzu_Cevap> GetbySoruId(int id)
        {
            System.Linq.Expressions.Expression<Func<SoruHavuzu_Cevap, bool>> filter = x => x.SoruId == id;
            return _serviceDal.GetList(filter);
        }

        [HttpPost]
        //[Route("/api/[controller]/GetbyOgranciId/{id}")]
        public IEnumerable<SoruHavuzu_Cevap> GetbyOgranciId(int id)
        {
            System.Linq.Expressions.Expression<Func<SoruHavuzu_Cevap, bool>> filter = x => x.CevaplayanOgrenciId == id;
            return _serviceDal.GetList(filter);
        }


        [HttpPost]
        public IEnumerable<SoruHavuzu_Cevap> GetbyDate(DateTime dt)
        {
            System.Linq.Expressions.Expression<Func<SoruHavuzu_Cevap, bool>> filter = x => x.GonderildigiTarih == dt;
            return _serviceDal.GetList(filter);
        }
    }
}
