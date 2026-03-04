
using System;
using System.Collections.Generic;
using System.Linq;

namespace AllOkulSite
{

    public class EfSoruHavuzu_SoruDal : Idal<SoruHavuzu_Soru>
    {

        public void Add(SoruHavuzu_Soru entity)
        {
            DataContext context = new DataContext();
            context.SoruHavuzu_Sorus.Add(entity);
            context.SaveChanges();

        }
        public List<SoruHavuzu_Soru> GetList(System.Linq.Expressions.Expression<Func<SoruHavuzu_Soru, bool>> filter = null)
        {
            DataContext context = new DataContext(); return context.SoruHavuzu_Sorus.Where(filter).ToList();
        }

        public void Delete(SoruHavuzu_Soru entity)
        {
            DataContext context = new DataContext();
            context.SoruHavuzu_Sorus.Remove(entity);
            context.SaveChanges();
        }

        public List<SoruHavuzu_Soru> GetAll()
        {
            DataContext context = new DataContext();
            return context.SoruHavuzu_Sorus.ToList();
        }

        public void Update(SoruHavuzu_Soru entity)
        {
            DataContext context = new DataContext();
            context.SoruHavuzu_Sorus.Update(entity);
            context.SaveChanges();
        }
    }
}