using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dominio.Modelos;
using Microsoft.AspNetCore.Http;

namespace Web.Models
{
    public class ViewModelPlanta
    {
        public Planta objP { get; set; }
        public IFormFile Foto { get; set; }
    }
}
