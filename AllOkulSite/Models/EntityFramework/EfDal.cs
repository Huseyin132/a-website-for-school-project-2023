using System.Collections.Generic;
using System.Linq;
using System;

namespace AllOkulSite
{
    public class EfDal<T> : Idal<T> where T : class,IEntity
    {

        public void Add(T entity)
        {
            DataContext context = new DataContext();
            context.Set<T>().Add(entity);
            context.SaveChanges();

        }
        public void AddList(List<T> entity)
        {
            DataContext context = new DataContext();
            foreach (var item in entity)
            {
                context.Set<T>().Add(item);
            }
          //  context.Set<T>().AddRange(entity);
            context.SaveChanges();

        }
        public List<T> GetList(System.Linq.Expressions.Expression<Func<T, bool>> filter = null)
        {
            DataContext context = new DataContext(); return context.Set<T>().Where(filter).ToList();
        }

        public void Delete(T entity)
        {
            DataContext context = new DataContext();
            context.Set<T>().Remove(entity);
            context.SaveChanges();
        }
        public void DeleteList(List<T> entity)
        {
            DataContext context = new DataContext();
            foreach (var item in entity)
            {
                context.Set<T>().Remove(item);
            }

            context.SaveChanges();

        }
        public List<T> GetAll()
        {
            DataContext context = new DataContext();
            return context.Set<T>().ToList();
        }

        public void Update(T entity)
        {
            DataContext context = new DataContext();
            context.Set<T>().Update(entity);
            context.SaveChanges();
        }
        public void UpdateList(List<T> entity)
        {
            DataContext context = new DataContext();
            foreach (var item in entity)
            {
                context.Set<T>().Update(item);
            }
          //  context.Set<T>().UpdateRange(entity);
            context.SaveChanges();

        }
    }
}
