using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AllOkulSite
{
    public interface Idal<T>
    {
        public List<T> GetList(System.Linq.Expressions.Expression<Func<T, bool>> filter = null);
        List<T> GetAll();
        void Add(T entity);
        void Delete(T entity);
        void Update(T entity);

    }
}
