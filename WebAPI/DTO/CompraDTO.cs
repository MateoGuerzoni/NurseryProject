using Dominio.Modelos;
using System;
using System.Collections;
using System.Collections.Generic;

namespace WebAPI.DTO
{
    public class CompraDTO
    {
        //idCompra, fecha, total, nombre científico y la cantidad de cada planta comprada.
        public int idCompra { get; set; }
        public DateTime fechaCompra { get; set; }
        public decimal total { get; set; }
        public List<ItemCompraDTO> plantas { get; set; }
        public CompraDTO()
        {
            this.plantas = new List<ItemCompraDTO>();
        }
        public CompraDTO(int idCompra, DateTime fechaCompra, decimal total, List<ItemCompraDTO> plantas)
        {
            this.idCompra = idCompra;
            this.fechaCompra = fechaCompra;
            this.total = total;
            this.plantas = plantas;
        }
    }
}
