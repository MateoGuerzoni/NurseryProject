using System;
using System.Collections.Generic;
using System.Text;

namespace AccesoDatos.ExcepcionesInfra
{
    public class NoExisteElementoException : Exception
    {
        public NoExisteElementoException(string mensaje) : base(mensaje)
        {

        }
    }
}
