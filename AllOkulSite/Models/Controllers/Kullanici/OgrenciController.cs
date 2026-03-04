using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace AllOkulSite.Controllers
{
    [Route("api/[controller]/[Action]")]
    [ApiController]
    public class OgrenciController : ControllerBase
    {
        private readonly Idal<Ogrenci> _serviceDal = new EfOgrenciDal();


        [HttpPost]
        public IEnumerable<Ogrenci> GetAll()
        {
            return _serviceDal.GetAll();
        }
        [HttpPost]
        public void Add(Ogrenci Entity)
        {
            _serviceDal.Add(Entity);
        }
        [HttpDelete("{entity}")]
        public void Delete(Ogrenci entity)
        {
            _serviceDal.Delete(entity);
        }
        [HttpPut("{entity}")]
        public void Update(Ogrenci e)
        {
            _serviceDal.Update(e);
        }

        [HttpPost]
       // [Route("/api/[controller]/GetbyId/{ıd}")]
        public IEnumerable<Ogrenci> GetbyId(int ıd)
        {
            System.Linq.Expressions.Expression<Func<Ogrenci, bool>> filter = x => x.UserBaseId == ıd;
            return _serviceDal.GetList(filter);
        }


        

        [HttpPost]
       // [Route("/api/[controller]/GetbySube/{Sube}")]
        public IEnumerable<Ogrenci> GetbySube(string Sube)
        {
            System.Linq.Expressions.Expression<Func<Ogrenci, bool>> filter = x => x.Subesi == Sube;
            return _serviceDal.GetList(filter);
        }
        [HttpPost]
// [Route("/api/[controller]/GetbySinifi/{Sinifi}")]
        public IEnumerable<Ogrenci> GetbySinifi(string Sinifi)
        {
            System.Linq.Expressions.Expression<Func<Ogrenci, bool>> filter = x => x.Sinifi == Sinifi;
            return _serviceDal.GetList(filter);
        }
        [HttpPost]
       // [Route("/api/[controller]/GetbyOgrenciNo/{id}")]
        public IEnumerable<Ogrenci> GetbyOgrenciNo(int id)
        {
            System.Linq.Expressions.Expression<Func<Ogrenci, bool>> filter = x => x.OgrenciNo == id;
            return _serviceDal.GetList(filter);
        }

    }
}
