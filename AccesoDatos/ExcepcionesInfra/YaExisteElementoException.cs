using System;
using System.Collections.Generic;
using System.Text;

namespace AccesoDatos.ExcepcionesInfra
{
    public class YaExisteElementoException : Exception
    {
        public YaExisteElementoException(string mensaje) : base(mensaje)
        {

        }
    }
}
