using System;
using System.Collections.Generic;
using System.Text;

namespace AccesoDatos.ExcepcionesInfra
{
    public class ParametroInvalidoException : Exception
    {
        public ParametroInvalidoException(string mensaje) : base(mensaje)
        {

        }
    }
}
