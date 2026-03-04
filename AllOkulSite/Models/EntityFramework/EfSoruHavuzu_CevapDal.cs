
using System;
using System.Collections.Generic;
using System.Linq;

namespace AllOkulSite
{
   
    public class EfSoruHavuzu_CevapDal : Idal<SoruHavuzu_Cevap>
    {

        public void Add(SoruHavuzu_Cevap entity)
        {
            DataContext context = new DataContext();
            context.SoruHavuzu_Cevaps.Add(entity);
            context.SaveChanges();

        }
        public List<SoruHavuzu_Cevap> GetList(System.Linq.Expressions.Expression<Func<SoruHavuzu_Cevap, bool>> filter = null)
        {
            DataContext context = new DataContext(); return context.SoruHavuzu_Cevaps.Where(filter).ToList();
        }

        public void Delete(SoruHavuzu_Cevap entity)
        {
            DataContext context = new DataContext();
            context.SoruHavuzu_Cevaps.Remove(entity);
            context.SaveChanges();
        }

        public List<SoruHavuzu_Cevap> GetAll()
        {
            DataContext context = new DataContext();
            return context.SoruHavuzu_Cevaps.ToList();
        }

        public void Update(SoruHavuzu_Cevap entity)
        {
            DataContext context = new DataContext();
            context.SoruHavuzu_Cevaps.Update(entity);
            context.SaveChanges();
        }
    }
}
