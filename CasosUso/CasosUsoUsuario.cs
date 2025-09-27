using System;
using System.Collections.Generic;
using System.Text;
using Dominio.InterfacesRepositorio;
using Dominio.Modelos;

namespace CasosUso
{
    public class CasosUsoUsuario
    {
        private IRepositorioUsuario repoUsuario;

        public CasosUsoUsuario(IRepositorioUsuario repositorioUsuario)
        {
            this.repoUsuario = repositorioUsuario;
        }

        public bool ChequearPorMailYPass(string pMail, string pPass)
        {
            return repoUsuario.ChequearPorMailYPass(pMail, pPass);
        }
        public void precargarUsuarios()
        {
            repoUsuario.precargarUsuarios();
        }
    }
}
