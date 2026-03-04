
using System;
using System.Collections.Generic;
using System.Linq;

namespace AllOkulSite
{

    public class EfDersProgramiDal : Idal<DersProgrami>
    {

        public void Add(DersProgrami entity)
        {
            DataContext context = new DataContext();
            context.DersProgramis.Add(entity);
            context.SaveChanges();

        }
        public List<DersProgrami> GetList(System.Linq.Expressions.Expression<Func<DersProgrami, bool>> filter = null)
        {
            DataContext context = new DataContext(); return context.DersProgramis.Where(filter).ToList();
        }

        public void Delete(DersProgrami entity)
        {
            DataContext context = new DataContext();
            context.DersProgramis.Remove(entity);
            context.SaveChanges();
        }

        public List<DersProgrami> GetAll()
        {
            DataContext context = new DataContext();
            return context.DersProgramis.ToList();
        }

        public void Update(DersProgrami entity)
        {
            DataContext context = new DataContext();
            context.DersProgramis.Update(entity);
            context.SaveChanges();
        }
    }
}