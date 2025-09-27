using CasosUso;
using Dominio.InterfacesRepositorio;
using Dominio.Modelos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.DTO;
using WebAPI.JSon;

namespace WebAPI.Controllers
{
    [Produces("application/json")]
    [ApiController]
    public class CompraController : ControllerBase
    {
        private IRepositorioCompra repo;
        private CasosUsoCompra cu;

        public CompraController(IRepositorioCompra pRepo, CasosUsoCompra pCU)
        {
            this.repo = pRepo;
            this.cu = pCU;
        }
        [HttpPost]
        [Route("v1/alta/plaza")]
        public IActionResult Add(Plaza unaCompra)
        {
            try
            {
                unaCompra.iva = PJson.obtenerIva();
                unaCompra.fecha = DateTime.Now;
                return Ok(cu.AgregarCompra(unaCompra));

            }
            catch
            {
                return StatusCode(400, "Error al realizar compra.");
            }
            
        }
        [HttpPost]
        [Route("v1/alta/importacion")]
        public IActionResult Add(Importacion unaCompra)
        {
            try
            {
                unaCompra.tasaArencelada = PJson.obtenerTasa();
                unaCompra.fecha = DateTime.Now;
                return Ok(cu.AgregarCompra(unaCompra));
            }
            catch
            {
                return StatusCode(400, "Error al realizar compra.");
            }

        }
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("v1/compras/tipoPlanta")]
        public IActionResult GetByTipoPlanta(int unIdTipoPlanta)
        {
            try
            {
                List<CompraDTO> listaEnviar = new List<CompraDTO>();
                CompraDTO unaCompraEnviar;
                ItemCompraDTO unItemEnviar;
                foreach (Compra unaCompra in cu.BuscarPorTipoPlanta(unIdTipoPlanta))
                {
                    //unaCompraEnviar = new CompraDTO(unaCompra.CompraId, unaCompra.fecha, unaCompra.precioTotal, unaCompra.plantasCompradas);
                    unaCompraEnviar = new CompraDTO(unaCompra.CompraId, unaCompra.fecha, unaCompra.precioTotal, new List<ItemCompraDTO>());
                    foreach (ItemCompra unItemCompra in unaCompra.plantasCompradas)
                    {
                        unItemEnviar = new ItemCompraDTO(unItemCompra.planta.nombreCientifico, unItemCompra.cantidad);
                        unaCompraEnviar.plantas.Add(unItemEnviar);
                    }
                    listaEnviar.Add(unaCompraEnviar);
                }
                return Ok(listaEnviar);
            }catch
            {
                return NotFound();
            }
            
        }
    }
}
