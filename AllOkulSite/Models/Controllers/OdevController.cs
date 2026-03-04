using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace AllOkulSite.Controllers
{
    [Route("api/[controller]/[Action]")]
    [ApiController]
    public class OdevController : ControllerBase
    {
        private readonly Idal<Odev> _serviceDal = new EfOdevDal();


        [HttpPost]
        public IEnumerable<Odev> GetAll()
        {
            return _serviceDal.GetAll();
        }
        [HttpPost]
        public void Add(Odev Entity)
        {
            _serviceDal.Add(Entity);

        }
        [HttpDelete("{entity}")]
        public void Delete(Odev entity)
        {
            _serviceDal.Delete(entity);
        }
        [HttpPut("{entity}")]
        public void Update(Odev e)
        {
            _serviceDal.Update(e);
        }

        [HttpPost]
        //[Route("/api/[controller]/GetbyId/{id}")]
        public IEnumerable<Odev> GetbyId(int id)
        {
            System.Linq.Expressions.Expression<Func<Odev, bool>> filter = x => x.Id == id;
            return _serviceDal.GetList(filter);
        }

        [HttpPost]
        public IEnumerable<Odev> GetbyFirstDate(DateTime dt)
        {
            System.Linq.Expressions.Expression<Func<Odev, bool>> filter = x => x.OdevVerilmeTarihi == dt;
            return _serviceDal.GetList(filter);
        }
        [HttpPost]
        public IEnumerable<Odev> GetbyLastDate(DateTime dt)
        {
            System.Linq.Expressions.Expression<Func<Odev, bool>> filter = x => x.Teslimtarihi == dt;
            return _serviceDal.GetList(filter);
        }

        [HttpPost]
        //[Route("/api/[controller]/GetbyOgrenciId/{id}")]
        public IEnumerable<Odev> GetbyOgrenciId(int id)
        {
            System.Linq.Expressions.Expression<Func<Odev, bool>> filter = x => x.OgrenciId == id;
            return _serviceDal.GetList(filter);
        }
        [HttpPost]
        //[Route("/api/[controller]/GetbyOgrenciId/{id}")]
        public IEnumerable<Odev> GetbyOgretmenId(int id)
        {
            System.Linq.Expressions.Expression<Func<Odev, bool>> filter = x => x.OgretmenId == id;
            return _serviceDal.GetList(filter);
        }
    }
}
