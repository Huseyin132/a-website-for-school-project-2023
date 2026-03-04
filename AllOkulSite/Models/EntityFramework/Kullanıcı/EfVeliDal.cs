
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AllOkulSite
{
    public class EfVeliDal : Idal<Veli>
    {

        public void Add(Veli entity)
        {
            DataContext context = new DataContext();
            
            context.Velis.Add(entity);
            
            context.SaveChanges();

        }
        public List<Veli> GetList(System.Linq.Expressions.Expression<Func<Veli, bool>> filter = null)
        {
            DataContext context = new DataContext(); return context.Velis.Where(filter).ToList();
        }

        public void Delete(Veli entity)
        {
            DataContext context = new DataContext();
            context.Velis.Remove(entity);
            context.SaveChanges();
        }

        public List<Veli> GetAll()
        {
            DataContext context = new DataContext();
            return context.Velis.ToList();
        }

        public void Update(Veli entity)
        {
            DataContext context = new DataContext();
            context.Velis.Update(entity);
            context.SaveChanges();
        }
    }
}
