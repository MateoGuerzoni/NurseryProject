using System;
using System.Collections.Generic;
using System.Text;
using Dominio.Modelos;

namespace Dominio.InterfacesRepositorio
{
    public interface IRepositorioPlanta : IRepositorio<Planta>
    {
        public IEnumerable<Planta> FindByNombre(string nombre);
        public IEnumerable<Planta> FindByTipo(int id);
        public IEnumerable<Planta> FindByAmbiente(string ambiente);
        public IEnumerable<Planta> FindByAltura(int alturaMax, int alturaMin);
    }
}
