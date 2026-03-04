
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AllOkulSite
{
    public class EfTestSonucuDal : Idal<TestSonucu>
    {

        public void Add(TestSonucu entity)
        {
            DataContext context = new DataContext();
            context.TestSonucus.Add(entity);
            context.SaveChanges();

        }
        public List<TestSonucu> GetList(System.Linq.Expressions.Expression<Func<TestSonucu, bool>> filter = null)
        {
            DataContext context = new DataContext(); return context.TestSonucus.Where(filter).ToList();
        }

        public void Delete(TestSonucu entity)
        {
            DataContext context = new DataContext();
            context.TestSonucus.Remove(entity);
            context.SaveChanges();
        }

        public List<TestSonucu> GetAll()
        {
            DataContext context = new DataContext();
            return context.TestSonucus.ToList();
        }

        public void Update(TestSonucu entity)
        {
            DataContext context = new DataContext();
            context.TestSonucus.Update(entity);
            context.SaveChanges();
        }
    }
}