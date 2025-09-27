using Dominio.Modelos;
using System;
using System.Collections.Generic;
using System.Text;
using Dominio.InterfacesRepositorio;

namespace CasosUso
{
    public class CasosUsoIluminacion
    {
        private IRepositorioIluminacion repoIluminacion;

        public CasosUsoIluminacion(IRepositorioIluminacion repoIluminacion)
        {
            this.repoIluminacion = repoIluminacion;
        }

        public Iluminacion BuscarIluminacion(int unId)
        {
            return repoIluminacion.FindById(unId);
        }

        public IEnumerable<Iluminacion> ListarIluminaciones()
        {
            return repoIluminacion.FindAll();
        }




    }
}
