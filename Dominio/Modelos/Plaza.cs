using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Dominio.Modelos
{
    public class Plaza : Compra
    {
        public Plaza()
        {
        }

        public Plaza(List<ItemCompra> plantasCompradas, bool flete, decimal costoFlete): base(plantasCompradas)
        {
            this.flete = flete;
            this.costoFlete = costoFlete;
        }

        [Column(TypeName = "decimal")]
        public decimal iva { get; set; }
        public bool flete { get; set; }

        [Column(TypeName = "money")]
        public decimal costoFlete { get; set; }

        public override decimal calcularTotal()
        {
            decimal calculoIVA = (100 + this.iva) / 100;
            if (this.flete)
            {
                decimal total = (base.calcularTotal() * calculoIVA + this.costoFlete);

                return total;
            }
            else
            {
                
                decimal total = (base.calcularTotal() * calculoIVA);
                return total;
            }

        }

    }
}
