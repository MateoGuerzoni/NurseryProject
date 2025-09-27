using System;
using System.Collections.Generic;
using System.Text;
using Dominio.Interfaces;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Dominio.Modelos
{
    public class FichaCuidados : IValidar
    {
        [Key]
        public int FichaCuidadosId { get; set; } 

        public int frecuenciaRiego { get; set; }

        public string unidadRiego { get; set; }

        [Column(TypeName = "decimal(5, 2)")]
        public decimal temperatura { get; set; }

        [ForeignKey("IluminacionId")]
        public Iluminacion iluminacion { get; set; }

        [ForeignKey("PlantaId")]
        public Planta planta { get; set; }


        public FichaCuidados() {
            this.iluminacion = new Iluminacion();
        }

        public string CuidadoString()
        {
            string cuidado = $"Regar cada {frecuenciaRiego} ";
            if (unidadRiego == "D")
            {
                cuidado += "dias";
            }
            else
            {
                cuidado += "semanas";
            }
            //cuidado += $"mantener a {temperatura}C° con {iluminacion.tipo}";
            return cuidado;
        }
        public bool Validar()
        {
            throw new NotImplementedException();
        }
    }
}
