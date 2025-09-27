using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dominio.InterfacesRepositorio;
using Dominio.Modelos;
using CasosUso;
using Microsoft.AspNetCore.Session;
using Microsoft.AspNetCore.Http;

namespace Web.Controllers
{
    public class TipoController : Controller
    {
        private IRepositorioTipo repo;
        private CasosUsoTipo cu;

        public TipoController(IRepositorioTipo pRepo, CasosUsoTipo pCU)
        {
            this.repo = pRepo;
            this.cu = pCU;
        }

        [HttpGet]
        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("logeado") != "1")
            {
                return Redirect("/Usuario/Index");
            }
            ViewBag.listaTipo = cu.ListarTipos();
            return View();
        }
        public IActionResult Add()
        {
            if (HttpContext.Session.GetString("logeado") != "1")
            {
                return Redirect("/Usuario/Index");
            }
            return View(new Tipo());
        }
        public IActionResult Ver(int id)
        {
            if (HttpContext.Session.GetString("logeado") != "1")
            {
                return Redirect("/Usuario/Index");
            }
            Tipo unT = cu.BuscarPorId(id);
            return View(unT);
        }
        public IActionResult Editar(int id, string descripcion)
        {
            if (HttpContext.Session.GetString("logeado") != "1")
            {
                return Redirect("/Usuario/Index");
            }
            Tipo unT = cu.BuscarPorId(id);
            unT.descripcion = descripcion.Trim();

            if (cu.EditarDescripcion(unT))
            {
                ViewBag.mensajeEliminar = "Descripcion editada exitosamente.";
            }
            else
            {
                ViewBag.mensajeEliminar = "No se pudo editar la descripcion.";
            }
            ViewBag.listaTipo = cu.ListarTipos();
            return View("Index");
        }
        [HttpPost]
        public IActionResult Add(Tipo unT)
        {
            if (HttpContext.Session.GetString("logeado") != "1")
            {
                return Redirect("/Usuario/Index");
            }
            if (unT.nombre != null && unT.descripcion != null)
            {
                unT.nombre = unT.nombre.Trim();
                unT.descripcion = unT.descripcion.Trim();
            }
            if (cu.AgregarTipo(unT))
            {
                ViewBag.mensajeAgregar = "Tipo creado exitosamente.";
                ViewBag.listaTipo = cu.ListarTipos();
                return View("Index");
            }
            else
            {
                ViewBag.mensajeError = "No se pudo agregar el tipo, verifique los datos ingresados.";
                return View(unT);
            }
        }
        public IActionResult Remove(int id)
        {
            if (HttpContext.Session.GetString("logeado") != "1")
            {
                return Redirect("/Usuario/Index");
            }
            if (cu.EliminarTipo(id))
            {
                ViewBag.mensajeEliminar = "Tipo eliminado exitosamente.";
            }
            else
            {
                ViewBag.mensajeEliminarErr = "No se pudo eliminar el tipo.";
            }
            ViewBag.listaTipo = cu.ListarTipos();
            return View("Index");
        }
        public IActionResult Buscar(string nombre)
        {
            if (HttpContext.Session.GetString("logeado") != "1")
            {
                return Redirect("/Usuario/Index");
            }
            ViewBag.listaTipo =  cu.BuscarPorNombre(nombre);
            return View("Index");
        }
    }
}
