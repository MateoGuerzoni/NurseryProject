using System;
using System.Collections.Generic;
using System.Text;
using Dominio.Interfaces;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Dominio.Modelos
{
    public class ItemCompra: IValidar
    {
        public ItemCompra(int plantaId, int cantidad, decimal precioUnitario)
        {
            this.PlantaId = plantaId;
            this.cantidad = cantidad;
            this.precioUnitario = precioUnitario;
        }

        public ItemCompra()
        {
        }

        [Key]
        public int ItemCompraId { get; set; }
    
        [ForeignKey("PlantaId")]
        public int PlantaId { get; set; }
        public Planta planta { get; set; }

        [ForeignKey("CompraId")]
        public Compra compra { get; set; }

        [Required]
        public int cantidad { get; set; }

        [Required]
        [Column(TypeName = "money")]
        public decimal precioUnitario { get; set; }

        public bool Validar()
        {
            throw new NotImplementedException();
        }

        public decimal calculoPrecioFinal()
        {
            decimal total = precioUnitario * cantidad;

            return total;
        }

    }
}
