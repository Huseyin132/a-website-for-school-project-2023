using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace AllOkulSite.Controllers
{
    #region  //// GET: api/<RandevuController>
    //[HttpPost]
    //public IEnumerable<string> Get()
    //{
    //    return new List<string> { "value1", "value2" };
    //}

    //// GET api/<RandevuController>/5
    //[HttpGet("{id}")]
    //public string Get(int id)
    //{
    //    return "value";
    //}

    //// POST api/<RandevuController>
    //[HttpPost]
    //public void Post([FromBody] string value)
    //{
    //}

    //// PUT api/<RandevuController>/5
    //[HttpPut("{id}")]
    //public void Put(int id, [FromBody] string value)
    //{
    //}

    //// DELETE api/<RandevuController>/5
    //[HttpDelete("{id}")]
    //public void Delete(int id)
    //{
    //}

    #endregion
    [Route("api/[controller]/[Action]")]
    [ApiController]
    public class RandevuController : ControllerBase
    {
        private readonly Idal<Randevu> _serviceDal = new EfRandevuDal();


        [HttpPost]
        public IEnumerable<Randevu> GetAll()
        {
            return _serviceDal.GetAll();
        }
        [HttpPost]
        public void Add(Randevu Entity)
        {
            _serviceDal.Add(Entity);
        }
        [HttpDelete("{entity}")]
        public void Delete(Randevu entity)
        {
            _serviceDal.Delete(entity);
        }
        [HttpPut("{entity}")]
        public void Update(Randevu e)
        {
            _serviceDal.Update(e);
        }

        [HttpPost]
       // [Route("/api/[controller]/GetbyId/{id}")]
        public IEnumerable<Randevu> GetbyId(int id)
        {
            System.Linq.Expressions.Expression<Func<Randevu, bool>> filter = x => x.Id == id;
            return _serviceDal.GetList(filter);
        }

        [HttpPost]
        public IEnumerable<Randevu> GetbyDate(DateTime dt)
        {
            System.Linq.Expressions.Expression<Func<Randevu, bool>> filter = x => x.Tarih == dt;
            return _serviceDal.GetList(filter);
        }





    }
}
