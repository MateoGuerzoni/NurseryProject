using System;
using System.Collections.Generic;
using System.Text;
using Dominio.Modelos;

namespace Dominio.InterfacesRepositorio
{
    public interface IRepositorioIluminacion : IRepositorio<Iluminacion>
    {
        public Iluminacion BuscarIluminacion(int unId);

        //public void precargarIluminacion();

    }
}
