
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AllOkulSite
{
    public interface IEntityController<T> where T:class,IEntity
    {
        public IEnumerable<List<T>> GetAll();
        public void Add(T Entity);
        public void Delete(T Entity);
        public void Update(T Entity);
        public IEnumerable<List<T>> GetbyId(int ıd);
    }
}
