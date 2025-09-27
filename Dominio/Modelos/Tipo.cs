using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Dominio.Interfaces;
using System.ComponentModel.DataAnnotations;


namespace Dominio.Modelos
{
    public class Tipo : IValidar
    {
        //public Tipo(){}

        [Key]
        public int TipoId { get; set; }
        [Required]
        public string nombre { get; set; }

        [Required]
        public string descripcion { get; set; }
        public Tipo() { }

        public Tipo(int id, string nombre, string descripcion)
        {
            this.TipoId = id;
            this.nombre = nombre;
            this.descripcion = descripcion;
        }

        public bool Validar()
        {
            bool valido = false;
            if (descripcion != null && nombre != null)
            {
                if (descripcion.Length > 10 && descripcion.Length <= 200 && nombre.Length > 0 && nombre.Length <= 30 && !nombre.Any(c => char.IsDigit(c))) {
                    valido = true;
                }
            }                         

            return valido;
        }
        
        public override bool Equals(Object o)
        {
            Tipo tipo = (Tipo)o;
            return tipo.nombre.Equals(nombre);
        }
    }
}
