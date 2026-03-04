
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AllOkulSite
{
    public class EfDersBolumuDal : Idal<DersBolumu>
    {

        public void Add(DersBolumu entity)
        {
            DataContext context = new DataContext();
            context.DersBolumus.Add(entity);
            context.SaveChanges();

        }
        public List<DersBolumu> GetList(System.Linq.Expressions.Expression<Func<DersBolumu, bool>> filter = null)
        {
            DataContext context = new DataContext(); return context.DersBolumus.Where(filter).ToList();
        }

        public void Delete(DersBolumu entity)
        {
            DataContext context = new DataContext();
            context.DersBolumus.Remove(entity);
            context.SaveChanges();
        }

        public List<DersBolumu> GetAll()
        {
            DataContext context = new DataContext();
            return context.DersBolumus.ToList();
        }

        public void Update(DersBolumu entity)
        {
            DataContext context = new DataContext();
            context.DersBolumus.Update(entity);
            context.SaveChanges();
        }
    }
}