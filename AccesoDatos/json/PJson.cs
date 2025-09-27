using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.Configuration;

namespace AccesoDatos.json
{
    public class PJson
    {
        static private int obtenerValor(string clave)
        {
            IConfiguration configuracion = new ConfigurationBuilder()
                                .AddJsonFile("appSettings.json").Build();

            string valor = configuracion.GetSection(clave).Value;
            if (string.IsNullOrEmpty(valor))
            {
                throw new Exception
                    (@" No se puede continuar, no sabemos con qué base de datos trabajar. Revise el archivo de configuración");
            }
            return int.Parse(valor);
        }
        static public int obtenerMin()
        {
            return obtenerValor("largoMinDescP");
        }
        static public int obtenerMax() {
            return obtenerValor("largoMaxDescP");
        }
    }
}
