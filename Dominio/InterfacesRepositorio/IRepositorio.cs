using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace Dominio.InterfacesRepositorio
{
    public interface IRepositorio<T> where T : class
    {
        public bool Add(T obj);
        public IEnumerable<T> FindAll();
        public T FindById(int id);
        public bool Remove(int id);
        public bool Update(T obj);
    }
}
