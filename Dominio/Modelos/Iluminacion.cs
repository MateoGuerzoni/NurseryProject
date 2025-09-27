using System;
using System.Collections.Generic;
using System.Text;
using Dominio.Interfaces;
using System.ComponentModel.DataAnnotations;


namespace Dominio.Modelos
{
    public class Iluminacion : IValidar
    {
        [Key]
        public int IluminacionId { get; set; } 
        
        [Required]
        public string tipo { get; set; }

        public Iluminacion() { }

        public bool Validar()
        {
            throw new NotImplementedException();
        }
    }
}
