
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AllOkulSite
{
    public class EfOgretmenDal : Idal<Ogretmen>
    {

        public void Add(Ogretmen entity)
        {
            DataContext context = new DataContext();
            context.Ogretmens.Add(entity);
            context.SaveChanges();

        }
        public List<Ogretmen> GetList(System.Linq.Expressions.Expression<Func<Ogretmen, bool>> filter = null)
        {
            DataContext context = new DataContext(); return context.Ogretmens.Where(filter).ToList();
        }

        public void Delete(Ogretmen entity)
        {
            DataContext context = new DataContext();
            context.Ogretmens.Remove(entity);
            context.SaveChanges();
        }

        public List<Ogretmen> GetAll()
        {
            DataContext context = new DataContext();
            return context.Ogretmens.ToList();
        }

        public void Update(Ogretmen entity)
        {
            DataContext context = new DataContext();
            context.Ogretmens.Update(entity);
            context.SaveChanges();
        }
    }
}
