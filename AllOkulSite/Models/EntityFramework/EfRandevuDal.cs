
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AllOkulSite
{
    public class EfRandevuDal : Idal<Randevu>
    {
       
        public void Add(Randevu entity)
        {
            DataContext context = new DataContext();
            context.Randevus.Add(entity);
            context.SaveChanges();

        }
        public List<Randevu> GetList(System.Linq.Expressions.Expression<Func<Randevu, bool>> filter = null)
        {
            DataContext context = new DataContext(); return context.Randevus.Where(filter).ToList();
        }

        public void Delete(Randevu entity)
        {
            DataContext context = new DataContext();
            context.Randevus.Remove(entity);
            context.SaveChanges();
        }

        public List<Randevu> GetAll()
        {
            DataContext context = new DataContext();
            return context.Randevus.ToList();
        }

        public void Update(Randevu entity)
        {
            DataContext context = new DataContext();
            context.Randevus.Update(entity);
            context.SaveChanges();
        }
    }
}