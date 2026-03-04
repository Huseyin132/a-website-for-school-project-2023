using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace AllOkulSite.Controllers
{
    [Route("api/[controller]/[Action]")]
    [ApiController]
    public class TestSonucuController : ControllerBase
    {
        private readonly Idal<TestSonucu> _serviceDal = new EfTestSonucuDal();


        [HttpPost]
        public IEnumerable<TestSonucu> GetAll()
        {
            return _serviceDal.GetAll();
        }
        [HttpPost]
        public void Add(TestSonucu Entity)
        {
            _serviceDal.Add(Entity);

        }
        [HttpDelete("{entity}")]
        public void Delete(TestSonucu entity)
        {
            _serviceDal.Delete(entity);
        }
        [HttpPut("{entity}")]
        public void Update(TestSonucu e)
        {
            _serviceDal.Update(e);
        }

        [HttpPost]
        //[Route("/api/[controller]/GetbyId/{id}")]
        public IEnumerable<TestSonucu> GetbyId(int id)
        {
            System.Linq.Expressions.Expression<Func<TestSonucu, bool>> filter = x => x.Id == id;
            return _serviceDal.GetList(filter);
        }

        [HttpPost]
        public IEnumerable<TestSonucu> GetbyDate(DateTime dt)
        {
            System.Linq.Expressions.Expression<Func<TestSonucu, bool>> filter = x => x.YuklenmeTarihi == dt;
            return _serviceDal.GetList(filter);
        }

        [HttpPost]
        //[Route("/api/[controller]/GetbyOgrenciId/{id}")]
        public IEnumerable<TestSonucu> GetbyOgrenciId(int id)
        {
            System.Linq.Expressions.Expression<Func<TestSonucu, bool>> filter = x => x.OgrenciId == id;
            return _serviceDal.GetList(filter);
        }
    }
}
