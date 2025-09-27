using System;
using System.Collections.Generic;
using System.Text;
using Dominio.InterfacesRepositorio;
using Dominio.Modelos;
using AccesoDatos.EF;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using AccesoDatos.ExcepcionesInfra;

namespace AccesoDatos.EF
{
    public class RepositorioUsuario : IRepositorioUsuario
    {
        ViveroContext _db;
        public RepositorioUsuario(ViveroContext db)
        {
            _db = db;
        }
        public void precargarUsuarios()
        {
            Usuario unU = new Usuario();
            unU.mail = "nahuel@mail.com";
            unU.password = "Nahuel123";
            if (!ChequearPorMailYPass(unU.mail, unU.password))
            {
                _db.Usuario.Add(unU);
                _db.SaveChanges();
            }
            Usuario unU2 = new Usuario();
            unU2.mail = "joaco@mail.com";
            unU2.password = "Joaco123";
            if (!ChequearPorMailYPass(unU2.mail, unU2.password))
            {
                _db.Usuario.Add(unU2);
                _db.SaveChanges();
            }
            Usuario unU3 = new Usuario();
            unU3.mail = "nick@mail";
            unU3.password = "Nick123";
            if (!ChequearPorMailYPass(unU3.mail, unU3.password))
            {
                _db.Usuario.Add(unU3);
                _db.SaveChanges();
            }
        }
        public bool Add(Usuario obj)
        {
            throw new NotImplementedException();
        }
        public bool Remove(int id)
        {
            throw new NotImplementedException();
        }

        public Usuario FindById(int id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Usuario> FindAll()
        {
            throw new NotImplementedException();
        }

        public bool Update(Usuario obj)
        {
            throw new NotImplementedException();
        }

        public bool ChequearPorMailYPass(string pMail, string pPass)
        {
            bool exito = false;
            Usuario unUsuario = _db.Usuario
            .FirstOrDefault(a => a.mail == pMail && a.password == pPass);
            exito = unUsuario != null;
            return exito;
        }
    }
}
