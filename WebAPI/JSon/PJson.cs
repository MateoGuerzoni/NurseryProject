using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.Configuration;

namespace WebAPI.JSon
{
    public class PJson
    {
        static public decimal obtenerIva()
        {
            IConfiguration configuracion = new ConfigurationBuilder()
                                .AddJsonFile("appSettings.json").Build();

            decimal valor = decimal.Parse(configuracion.GetSection("iva").Value);
            if (valor == null)
            {
                throw new Exception
                    (@" No se puede continuar, no sabemos con qué base de datos trabajar. Revise el archivo de configuración");
            }
            return valor;
        }

        static public int obtenerTasa()
        {
            IConfiguration configuracion = new ConfigurationBuilder()
                                .AddJsonFile("appSettings.json").Build();

            int valor = int.Parse(configuracion.GetSection("tasaDGI").Value);
            if (valor == null)
            {
                throw new Exception
                    (@" No se puede continuar, no sabemos con qué base de datos trabajar. Revise el archivo de configuración");
            }
            return valor;
        }
    }
}
