using System;
using System.Collections.Generic;
using System.Text;

namespace AccesoDatos.ExcepcionesInfra
{
    public class ElementoInvalidoException : Exception
    {
        public ElementoInvalidoException(string mensaje) : base(mensaje)
        {

        }
    }
}
