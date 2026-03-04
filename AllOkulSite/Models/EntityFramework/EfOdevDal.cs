
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AllOkulSite
{
    public class EfOdevDal : Idal<Odev>
    {

        public void Add(Odev entity)
        {
            DataContext context = new DataContext();
    /**/        context.Set<Odev>().Add(entity);
            context.SaveChanges();

        }
        public List<Odev> GetList(System.Linq.Expressions.Expression<Func<Odev, bool>> filter = null)
        {
            DataContext context = new DataContext(); return context.odevs.Where(filter).ToList();
        }

        public void Delete(Odev entity)
        {
            DataContext context = new DataContext();
            context.odevs.Remove(entity);
            context.SaveChanges();
        }

        public List<Odev> GetAll()
        {
            DataContext context = new DataContext();
            return context.odevs.ToList();
        }

        public void Update(Odev entity)
        {
            DataContext context = new DataContext();
            context.odevs.Update(entity);
            context.SaveChanges();
        }
    }
}