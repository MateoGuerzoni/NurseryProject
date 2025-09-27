using System;
using Dominio.Modelos;
using Dominio.InterfacesRepositorio;
using System.Collections.Generic;

namespace CasosUso
{
    public class CasosUsoCompra
    {
        private IRepositorioCompra repoCompra;

        public CasosUsoCompra(IRepositorioCompra repoCompra)
        {
            this.repoCompra = repoCompra;
        }

        public bool AgregarCompra(Compra unaCompra)
        {
            return repoCompra.Add(unaCompra);
        }

        public IEnumerable<Compra> BuscarPorTipoPlanta(int unTipoId)
        {
            return repoCompra.FindByTipoPlanta(unTipoId);
        }
    }
}
