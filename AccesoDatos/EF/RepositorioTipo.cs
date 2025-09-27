using System;
using System.Collections.Generic;
using System.Text;
using Dominio.InterfacesRepositorio;
using Dominio.Modelos;
using AccesoDatos.EF;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace AccesoDatos.EF
{
    public class RepositorioTipo : IRepositorioTipo
    {
        ViveroContext _db;
        private object like;

        public RepositorioTipo(ViveroContext db)
        {
            _db = db;
        }

        public bool Add(Tipo obj)
        {
            IEnumerable<Tipo> unT = FindByNombre(obj.nombre);
            if (unT.Count() < 1)
            {
                _db.Tipo.Add(obj);
            }
            return _db.SaveChanges() >= 1;
        }

        public IEnumerable<Tipo> FindAll()
        {
            try
            {
                return _db.Tipo.ToList();
            }
            catch (Exception e)
            {
                throw new Exception($"Error en FindAll {e.Message}");
            }
        }
        public Tipo FindById(int id)
        {
            Tipo unT = _db.Tipo
            .FirstOrDefault(a => a.TipoId == id);
            return unT;
        }

        public bool Remove(int id)
        {
            Tipo unT = FindById(id);
            try
            {
                _db.Tipo.Remove(unT);
                _db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool Update(Tipo obj)
        {
            try
            {
                _db.Tipo.Update(obj);
                return _db.SaveChanges() >= 1;
            }
            catch
            {
                return false;
            }
        }

        public IEnumerable<Tipo> FindByNombre(string nombre)
        {
            return _db.Tipo
                .Where(tip => tip.nombre.ToUpper().Trim()
                                    .Contains(nombre.ToUpper().Trim())).ToList();
        }
    }
}
