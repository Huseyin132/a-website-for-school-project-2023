using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace AllOkulSite.Controllers
{
    [Route("api/[controller]/[Action]")]
    [ApiController]
    public class VeliController : ControllerBase
    {
        private readonly Idal<Veli> _serviceDal = new EfVeliDal();


        [HttpPost]
        public IEnumerable<Veli> GetAll()
        {
            return _serviceDal.GetAll();
        }
        [HttpPost]
        public void Add(Veli Entity)
        {
            _serviceDal.Add(Entity);
        }
        [HttpDelete("{entity}")]
        public void Delete(Veli entity)
        {
            _serviceDal.Delete(entity);
        }
        [HttpPut("{entity}")]
        public void Update(Veli e)
        {
            _serviceDal.Update(e);
        }

        [HttpPost]
        //[Route("/api/[controller]/GetbyId/{ıd}")]
        public IEnumerable<Veli> GetbyId(int ıd)
        {
            System.Linq.Expressions.Expression<Func<Veli, bool>> filter = x => x.UserBaseId == ıd;
            return _serviceDal.GetList(filter);
        }

       
    }
}
