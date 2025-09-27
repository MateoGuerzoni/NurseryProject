using Dominio.InterfacesRepositorio;
using Dominio.Modelos;
using System;
using System.Collections.Generic;
using System.Text;
using Dominio.Interfaces;
using AccesoDatos.json;

namespace CasosUso
{
    public class CasosUsoPlantas
    {
        private IRepositorioPlanta repoPlantas;

        public CasosUsoPlantas(IRepositorioPlanta repo)
        {
            this.repoPlantas = repo;
        }

        public bool NuevaPlanta(Planta obj)
        {
            return repoPlantas.Add(obj);
        }

        public IEnumerable<Planta> ListarPlantas()
        {
            return repoPlantas.FindAll();
        }
        public Planta BuscarPorId(int id)
        {
            return repoPlantas.FindById(id);
        }

        public IEnumerable<Planta> BuscarPorNombre(string nombre)
        {
            return repoPlantas.FindByNombre(nombre);
        }

        public IEnumerable<Planta> BuscarPorTipo(int idTipo)
        {
            return repoPlantas.FindByTipo(idTipo);
        }

        public IEnumerable<Planta> BuscarPorAmbiente(string ambiente)
        {
            return repoPlantas.FindByAmbiente(ambiente);
        }

        public IEnumerable<Planta> BuscarPorAltura(int alturaMax, int alturaMin)
        {
            return repoPlantas.FindByAltura(alturaMax, alturaMin);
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
