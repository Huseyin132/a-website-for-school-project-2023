
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AllOkulSite
{
    public class EfKonuDal : Idal<Konu>
    {

        public void Add(Konu entity)
        {
            DataContext context = new DataContext();
            context.Konus.Add(entity);
            context.SaveChanges();

        }
        public List<Konu> GetList(System.Linq.Expressions.Expression<Func<Konu, bool>> filter = null)
        {
            DataContext context = new DataContext(); return context.Konus.Where(filter).ToList();
        }

        public void Delete(Konu entity)
        {
            DataContext context = new DataContext();
            context.Konus.Remove(entity);
            context.SaveChanges();
        }

        public List<Konu> GetAll()
        {
            DataContext context = new DataContext();
            return context.Konus.ToList();
        }

        public void Update(Konu entity)
        {
            DataContext context = new DataContext();
            context.Konus.Update(entity);
            context.SaveChanges();
        }
    }
}