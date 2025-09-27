using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics.CodeAnalysis;
using Dominio.Interfaces;
using System.Linq;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Dominio.Modelos
{
    public class Planta : IValidar
    {
        public Planta(int plantaId)
        {
            PlantaId = plantaId;
        }

        public Planta()
        {
        }

        [Key]
    public int PlantaId { get; set; }
    
    [Required]
    public string descripcion { get; set; }

    [Required]
    public string nombreCientifico { get; set; }

    [Required]
    public string nombreVulgar { get; set; }

    [Required]
    public string ambiente { get; set; }

    [Required]
    public int alturaMaxima { get; set; }

    [Required]
    public string foto { get; set; }

    [Required]
    public FichaCuidados fichaCuidados { get; set; }

    [ForeignKey("TipoId")]
    public Tipo tipo { get; set; }

    public bool Validar()
    {
            throw new NotImplementedException();
    }
    public string CambiarEspaciosPorUnderscor(string str)
    {
            str = str.Trim();
            return str.Replace(" ", "_");
    }
    }
}