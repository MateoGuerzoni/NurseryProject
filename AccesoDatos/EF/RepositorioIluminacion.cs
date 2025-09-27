using System;
using System.Collections.Generic;
using System.Text;
using Dominio.InterfacesRepositorio;
using Dominio.Modelos;
using AccesoDatos.EF;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.ComponentModel.DataAnnotations;

namespace AccesoDatos.EF
{
    public class RepositorioIluminacion : IRepositorioIluminacion
    {
        ViveroContext _db;

        public RepositorioIluminacion(ViveroContext db)
        {
            _db = db;
        }
        public bool Add(Iluminacion obj)
        {
            throw new NotImplementedException();
        }
        //public void precargarIluminacion()
        //{
        //    //Usuario unU = new Usuario();
        //    //unU.mail = "nahuel@mail.com";
        //    //unU.password = "Nahuel123";
        //    //if (!ChequearPorMailYPass(unU.mail, unU.password))
        //    //{
        //    //    _db.Usuario.Add(unU);
        //    //    _db.SaveChanges();
        //    //}
        //    //Usuario unU2 = new Usuario();
        //    //unU2.mail = "joaco@mail.com";
        //    //unU2.password = "Joaco123";
        //    //if (!ChequearPorMailYPass(unU2.mail, unU2.password))
        //    //{
        //    //    _db.Usuario.Add(unU2);
        //    //    _db.SaveChanges();
        //    //}
        //    //Usuario unU3 = new Usuario();
        //    //unU3.mail = "nick@mail";
        //    //unU3.password = "Nick123";
        //    //if (!ChequearPorMailYPass(unU3.mail, unU3.password))
        //    //{
        //    //    _db.Usuario.Add(unU3);
        //    //    _db.SaveChanges();
        //    //}
        //    Iluminacion ilu = new Iluminacion();
        
        //    ilu.IluminacionId = 1;
        //    ilu.tipo = "led";
        //    _db.Iluminacion.Add(ilu);
        //    _db.SaveChanges();

        //}

        public Iluminacion BuscarIluminacion(int unId)
        {
            Iluminacion unaI = _db.Iluminacion
            .FirstOrDefault(a => a.IluminacionId == unId);
            return unaI;
        }

        public IEnumerable<Iluminacion> FindAll()
        {
            try
            {
                return _db.Iluminacion.ToList();
            }
            catch (Exception e)
            {
                throw new Exception($"Error en FindAll {e.Message}");
            }
        }

        public Iluminacion FindById(int id)
        {
            Iluminacion unaI = _db.Iluminacion
            .FirstOrDefault(a => a.IluminacionId == id);
            return unaI;
        }

        public bool Remove(int id)
        {
            throw new NotImplementedException();
        }

        public bool Update(Iluminacion obj)
        {
            throw new NotImplementedException();
        }
    }
}
