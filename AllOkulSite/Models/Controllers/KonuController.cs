using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace AllOkulSite.Controllers
{
    [Route("api/[controller]/[Action]")]
    [ApiController]
    public class KonuController : ControllerBase
    {
        private readonly Idal<Konu> _serviceDal = new EfKonuDal();


        [HttpPost]
        public IEnumerable<Konu> GetAll()
        {
            return _serviceDal.GetAll();
        }
        [HttpPost]
        public void Add(Konu Entity)
        {
            _serviceDal.Add(Entity);
        }
        [HttpDelete("{entity}")]
        public void Delete(Konu entity)
        {
            _serviceDal.Delete(entity);
        }
        [HttpPut("{entity}")]
        public void Update(Konu e)
        {
            _serviceDal.Update(e);
        }

        [HttpPost]
        //[Route("/api/[controller]/GetbyId/{ıd}")]
        public IEnumerable<Konu> GetbyId(int ıd)
        {
            System.Linq.Expressions.Expression<Func<Konu, bool>> filter = x => x.Id == ıd;
            return _serviceDal.GetList(filter);
        }



        [HttpPost]
        //[Route("/api/[controller]/GetbyDersBolumId/{ıd}")]
        public IEnumerable<Konu> GetbyDersBolumId(int ıd)
        {
            System.Linq.Expressions.Expression<Func<Konu, bool>> filter = x => x.Id == ıd;
            return _serviceDal.GetList(filter);
        }


        [HttpPost]
        //[Route("/api/[controller]/GetbyKonu/{Konu}")]
        public IEnumerable<Konu> GetbyKonu(string Konu)
        {
            System.Linq.Expressions.Expression<Func<Konu, bool>> filter = x => x.konu == Konu;
            return _serviceDal.GetList(filter);
        }
    }
}
