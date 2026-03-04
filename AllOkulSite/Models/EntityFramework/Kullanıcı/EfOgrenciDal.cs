
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AllOkulSite
{
    public class EfOgrenciDal : Idal<Ogrenci>
    {

        public void Add(Ogrenci entity)
        {
            DataContext context = new DataContext();
            context.Ogrencis.Add(entity);
            context.SaveChanges();

        }
        public List<Ogrenci> GetList(System.Linq.Expressions.Expression<Func<Ogrenci, bool>> filter = null)
        {
            DataContext context = new DataContext(); return context.Ogrencis.Where(filter).ToList();
        }

        public void Delete(Ogrenci entity)
        {
            DataContext context = new DataContext();
            context.Ogrencis.Remove(entity);
            context.SaveChanges();
        }

        public List<Ogrenci> GetAll()
        {
            DataContext context = new DataContext();
            return context.Ogrencis.ToList();
        }

        public void Update(Ogrenci entity)
        {
            DataContext context = new DataContext();
            context.Ogrencis.Update(entity);
            context.SaveChanges();
        }
    }
}
