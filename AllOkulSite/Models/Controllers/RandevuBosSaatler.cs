using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace AllOkulSite.Controllers
{
    [Route("api/[controller]/[Action]")]
    [ApiController]
    public class RandevuBosSaatlerController : ControllerBase
    {
        private readonly Idal<RandevuBosSaatler> _serviceDal = new EfRandevuBosSaatlerDal();


        [HttpPost]
        public IEnumerable<RandevuBosSaatler> GetAll()
        {
            return _serviceDal.GetAll();
        }
        [HttpPost]
        public void Add(RandevuBosSaatler Entity)
        {
            _serviceDal.Add(Entity);
        }
        [HttpDelete("{entity}")]
        public void Delete(RandevuBosSaatler entity)
        {
            _serviceDal.Delete(entity);
        }
        [HttpPut("{entity}")]
        public void Update(RandevuBosSaatler e)
        {
            _serviceDal.Update(e);
        }

        [HttpPost]
        // [Route("/api/[controller]/GetbyId/{id}")]
        public IEnumerable<RandevuBosSaatler> GetbyId(int id)
        {
            System.Linq.Expressions.Expression<Func<RandevuBosSaatler, bool>> filter = x => x.Id == id;
            return _serviceDal.GetList(filter);
        }

        [HttpPost]
        public IEnumerable<RandevuBosSaatler> GetbyDate(DateTime dt)
        {
            System.Linq.Expressions.Expression<Func<RandevuBosSaatler, bool>> filter = x => x.Tarih == dt;
            return _serviceDal.GetList(filter);
        }





    }
    public class EfRandevuBosSaatlerDal : Idal<RandevuBosSaatler>
    {

        public void Add(RandevuBosSaatler entity)
        {
            DataContext context = new DataContext();
            context.RandevuBosSaatlers.Add(entity);
            context.SaveChanges();

        }
        public List<RandevuBosSaatler> GetList(System.Linq.Expressions.Expression<Func<RandevuBosSaatler, bool>> filter = null)
        {
            DataContext context = new DataContext(); return context.RandevuBosSaatlers.Where(filter).ToList();
        }

        public void Delete(RandevuBosSaatler entity)
        {
            DataContext context = new DataContext();
            context.RandevuBosSaatlers.Remove(entity);
            context.SaveChanges();
        }

        public List<RandevuBosSaatler> GetAll()
        {
            DataContext context = new DataContext();
            return context.RandevuBosSaatlers.ToList();
        }

        public void Update(RandevuBosSaatler entity)
        {
            DataContext context = new DataContext();
            context.RandevuBosSaatlers.Update(entity);
            context.SaveChanges();
        }
    }
}
