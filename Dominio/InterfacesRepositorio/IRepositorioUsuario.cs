using System;
using System.Collections.Generic;
using System.Text;
using Dominio.Modelos;

namespace Dominio.InterfacesRepositorio
{
    public interface IRepositorioUsuario : IRepositorio<Usuario>
    {
        public bool ChequearPorMailYPass(string pMail, string pPass);
        public void precargarUsuarios();
    }
}
