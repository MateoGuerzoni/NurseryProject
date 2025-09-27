using System;
using System.Collections.Generic;
using System.Text;
using Dominio.Modelos;

namespace Dominio.InterfacesRepositorio
{
    public interface IRepositorioCompra: IRepositorio<Compra>
    {
        public IEnumerable<Compra> FindByTipoPlanta(int unTipoId);
    }
}
