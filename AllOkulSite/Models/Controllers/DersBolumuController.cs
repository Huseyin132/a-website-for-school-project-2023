using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace AllOkulSite.Controllers
{
    [Route("api/[controller]/[Action]")]
    [ApiController]
    public class DersBolumuController : ControllerBase
    {
        private readonly Idal<DersBolumu> _serviceDal = new EfDersBolumuDal();


        [HttpPost]
        public IEnumerable<DersBolumu> GetAll()
        {
            return _serviceDal.GetAll();
        }
        [HttpPost]
        public void Add(DersBolumu Entity)
        {
            _serviceDal.Add(Entity);
        }
        [HttpDelete("{entity}")]
        public void Delete(DersBolumu entity)
        {
            _serviceDal.Delete(entity);
        }
        [HttpPut("{entity}")]
        public void Update(DersBolumu e)
        {
            _serviceDal.Update(e);
        }

        [HttpPost]
        //[Route("/api/[controller]/GetbyId/{ıd}")]
        public IEnumerable<DersBolumu> GetbyId(int ıd)
        {
            System.Linq.Expressions.Expression<Func<DersBolumu, bool>> filter = x => x.Id == ıd;
            return _serviceDal.GetList(filter);
        }

        [HttpPost]
        //[Route("/api/[controller]/GetbySinif/{S}")]
        public IEnumerable<DersBolumu> GetbySinif(string S)
        {
            System.Linq.Expressions.Expression<Func<DersBolumu, bool>> filter = x => x.Sinif == S;
            return _serviceDal.GetList(filter);
        }

        [HttpPost]
        //[Route("/api/[controller]/GetbyBolum/{B}")]
        public IEnumerable<DersBolumu> GetbyBolum(string B)
        {
            System.Linq.Expressions.Expression<Func<DersBolumu, bool>> filter = x => x.Bolum == B;
            return _serviceDal.GetList(filter);
        }
    }
}
