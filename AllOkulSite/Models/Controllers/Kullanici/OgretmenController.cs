using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace AllOkulSite.Controllers
{
    [Route("api/[controller]/[Action]")]
    [ApiController]
    public class OgretmenController : ControllerBase
    {
        private readonly Idal<Ogretmen> _serviceDal = new EfOgretmenDal();


        [HttpPost]
        public IEnumerable<Ogretmen> GetAll()
        {
            return _serviceDal.GetAll();
        }
        [HttpPost]
        public void Add(Ogretmen Entity)
        {
            _serviceDal.Add(Entity);
        }
        [HttpDelete("{entity}")]
        public void Delete(Ogretmen entity)
        {
            _serviceDal.Delete(entity);
        }
        [HttpPut("{entity}")]
        public void Update(Ogretmen e)
        {
            _serviceDal.Update(e);
        }

        [HttpPost]
        //[Route("/api/[controller]/GetbyId/{ıd}")]
        public IEnumerable<Ogretmen> GetbyId(int ıd)
        {
            System.Linq.Expressions.Expression<Func<Ogretmen, bool>> filter = x => x.UserBaseId == ıd;
            return _serviceDal.GetList(filter);
        }
       
    }
}
