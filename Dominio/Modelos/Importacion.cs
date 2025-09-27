using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;


namespace Dominio.Modelos
{
    public class Importacion : Compra
    {
        public Importacion()
        {
        }

        public Importacion(List<ItemCompra> plantasCompradas, decimal impuestoImportacion, bool americaDelSur, string descripcionSanitaria): base (plantasCompradas)
        {
            this.impuestoImportacion = impuestoImportacion;
            this.americaDelSur = americaDelSur;
            this.descripcionSanitaria = descripcionSanitaria;
        }

        [Column(TypeName = "money")]
        public decimal impuestoImportacion { get; set; }
        public bool americaDelSur { get; set; }
        public string descripcionSanitaria { get; set; }

        [Column(TypeName = "money")]
        public decimal tasaArencelada { get; set; }

        public override decimal calcularTotal()
        {
            if (this.americaDelSur)
            {
                decimal total = base.calcularTotal() + this.impuestoImportacion - this.tasaArencelada;

                return total;
            }
            else
            {
                decimal total = base.calcularTotal() + this.impuestoImportacion;

                return total;
            }

        }
    }
}
