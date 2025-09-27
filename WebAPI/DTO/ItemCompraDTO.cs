using Dominio.Modelos;
using System;
using System.Collections;
using System.Collections.Generic;

namespace WebAPI.DTO
{
    public class ItemCompraDTO
    {
        public string Nombre { get; set; }
        public int Cantidad { get; set; }
        public ItemCompraDTO(string nombre, int cantidad)
        {
            Nombre = nombre;
            Cantidad = cantidad;
        }

    }
}
