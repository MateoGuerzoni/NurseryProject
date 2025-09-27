using Dominio.Modelos;
using System;
using System.Collections.Generic;
using System.Text;
using Dominio.InterfacesRepositorio;
using System.Linq;
using AccesoDatos.json;

namespace CasosUso
{
    public class CasosUsoTipo
    {
        private IRepositorioTipo repoTipo;

        public CasosUsoTipo(IRepositorioTipo repositorioTipo)
        {
            this.repoTipo = repositorioTipo;
        }

        public bool AgregarTipo(Tipo unTipo)
        {
            return repoTipo.Add(unTipo);
        }

        public IEnumerable<Tipo> BuscarPorNombre(string nombre)
        {
            return repoTipo.FindByNombre(nombre);
        }

        public Tipo BuscarPorId(int id)
        {
            return repoTipo.FindById(id);
        }

        public bool EditarDescripcion(Tipo unT)
        {
            return repoTipo.Update(unT);
        }

        public bool EliminarTipo(int unId)
        {
            return repoTipo.Remove(unId);
        }

        public IEnumerable<Tipo> ListarTipos()
        {
            return repoTipo.FindAll();
        }
        public int descMin()
        {
            return PJson.obtenerMin();
        }
        public int descMax()
        {
            return PJson.obtenerMax();
        }

    }
}
