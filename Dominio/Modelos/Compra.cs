using System;
using System.Collections.Generic;
using System.Text;
using Dominio.Interfaces;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Dominio.Modelos
{
    public class Compra: IValidar
    {
        public Compra()
        {
        }

        public Compra(List<ItemCompra> plantasCompradas)
        {
            this.plantasCompradas = plantasCompradas;
        }

        [Key] //NUEVO
        public int CompraId { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime fecha { get; set; }

        public List<ItemCompra> plantasCompradas { get; set; }

        [Column(TypeName = "money")]
        public decimal precioTotal { get; set; }

        public bool Validar()
        {
            throw new NotImplementedException();
        }

        public virtual decimal calcularTotal()
        {
            decimal total = 0;

            foreach (ItemCompra unItem in plantasCompradas)
            {
                total += unItem.calculoPrecioFinal();
            }
            return total;
        }
    }
}
