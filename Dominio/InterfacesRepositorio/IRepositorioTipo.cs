using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Dominio.Modelos;

namespace Dominio.InterfacesRepositorio
{
    public interface IRepositorioTipo : IRepositorio<Tipo>
    {
        public IEnumerable<Tipo> FindByNombre(string nombre);
    }
}
