using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dominio.InterfacesRepositorio;
using CasosUso;
using Dominio.Modelos;
using Microsoft.AspNetCore.Session;
using Microsoft.AspNetCore.Http;
using Web.Models;
using System.IO;
using Microsoft.AspNetCore.Hosting;


namespace Web.Controllers
{
    public class PlantaController : Controller
    {
        private IRepositorioPlanta repo;
        private CasosUsoPlantas cu;
        private IRepositorioTipo repoTipo;
        private CasosUsoTipo cuTipo;
        private IRepositorioIluminacion repoIluminacion;
        private CasosUsoIluminacion cuIluminacion;
        private IWebHostEnvironment WebHostEnvironment;

        public PlantaController(IRepositorioPlanta pRepo, CasosUsoPlantas pCU, IRepositorioTipo tRepo, CasosUsoTipo tCU, IRepositorioIluminacion iRepo, CasosUsoIluminacion iCU, IWebHostEnvironment env)
        {
            this.repo = pRepo;
            this.cu = pCU;
            this.repoTipo = tRepo;
            this.cuTipo = tCU;
            this.repoIluminacion = iRepo;
            this.cuIluminacion = iCU;
            this.WebHostEnvironment = env;
        }
        [HttpGet]
        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("logeado") != "1")
            {
                return Redirect("/Usuario/Index");
            }
            ViewBag.Tipos = cuTipo.ListarTipos();
            ViewBag.listaPlantas = cu.ListarPlantas();
            return View();
        }
        public IActionResult Add()
        {
            if (HttpContext.Session.GetString("logeado") != "1")
            {
                return Redirect("/Usuario/Index");
            }
            ViewBag.Tipos = cuTipo.ListarTipos();
            ViewBag.Iluminaciones = cuIluminacion.ListarIluminaciones();
            ViewModelPlanta vmP = new ViewModelPlanta();
            vmP.objP = new Planta();
            vmP.objP.tipo = new Tipo();
            vmP.objP.fichaCuidados = new FichaCuidados();
            return View(vmP);
        }
        public IActionResult Ver(int idPlanta)
        {
            if (HttpContext.Session.GetString("logeado") != "1")
            {
                return Redirect("/Usuario/Index");
            }
            Planta unaP = cu.BuscarPorId(idPlanta);
            return View(unaP);
        }
        [HttpPost]
        public IActionResult Add(ViewModelPlanta vmP)
        {
            if (HttpContext.Session.GetString("logeado") != "1")
            {
                return Redirect("/Usuario/Index");
            }
            ViewBag.Tipos = cuTipo.ListarTipos();
            ViewBag.Iluminaciones = cuIluminacion.ListarIluminaciones();
            bool requisitos = vmP.objP.nombreCientifico != null && vmP.objP.nombreVulgar != null && vmP.objP.alturaMaxima > 0 && vmP.objP.descripcion != null && vmP.objP.fichaCuidados.frecuenciaRiego > 0;
            if (requisitos)
            {
                bool descDentroTope = vmP.objP.descripcion.Length >= cu.descMin() && vmP.objP.descripcion.Length <= cu.descMax();
                if (descDentroTope)
                {
                    vmP.objP.nombreCientifico = vmP.objP.nombreCientifico.Trim();
                    vmP.objP.nombreVulgar = vmP.objP.nombreVulgar.Trim();
                    vmP.objP.descripcion = vmP.objP.descripcion.Trim();
                    try
                    {
                        if (vmP.Foto is null || vmP.Foto.FileName == "")
                        {
                            throw new Exception("la imagen es obligatoria.");
                        }
                        string nombreFoto = vmP.Foto.FileName.Substring(vmP.Foto.FileName.Length - 4);
                        if (vmP.objP.nombreCientifico != null) nombreFoto = vmP.objP.CambiarEspaciosPorUnderscor(vmP.objP.nombreCientifico) + "_001" + nombreFoto; string rutaRaizApp = WebHostEnvironment.WebRootPath;
                        rutaRaizApp = Path.Combine(rutaRaizApp, "imagenes");
                        string rutaCompleta = Path.Combine(rutaRaizApp, nombreFoto);
                        FileStream stream = new FileStream(rutaCompleta, FileMode.Create);
                        vmP.Foto.CopyTo(stream);
                        vmP.objP.foto = nombreFoto;
                    }
                    catch (Exception e)
                    {
                        ViewBag.mensajeError = $"No se pudo agregar la planta, {e.Message}";
                        return View(vmP);
                    }
                    if (vmP.objP.tipo.TipoId != 0 && vmP.objP.fichaCuidados.iluminacion.IluminacionId != 0)
                    {
                        vmP.objP.tipo = cuTipo.BuscarPorId(vmP.objP.tipo.TipoId);
                        vmP.objP.fichaCuidados.iluminacion = cuIluminacion.BuscarIluminacion(vmP.objP.fichaCuidados.iluminacion.IluminacionId);
                        if (cu.NuevaPlanta(vmP.objP))
                        {
                            ViewBag.mensajeAgregar = "Planta agregada exitosamente.";
                            ViewBag.listaPlantas = cu.ListarPlantas();
                            return View("Index");
                        }
                        else
                        {
                            ViewBag.mensajeError = "No se pudo agregar la planta, verifique los datos ingresados.";
                        }
                    }
                    else
                    {
                        ViewBag.mensajeError = "Debe seleccionar un tipo de planta y uno de iluminación.";
                    }
                }
                else
                {
                    ViewBag.mensajeError = "La descripción debe ser de entre 10 y 500 caracteres.";
                }
            }
            else
            {
                ViewBag.mensajeError = "Todos los campos son obligatorios y la altura y frecuencia de riego mayor a 0.";
            }
            return View(vmP);
        }



        public IActionResult BuscarPorNombre(string nombre)
        {
            if (HttpContext.Session.GetString("logeado") != "1")
            {
                return Redirect("/Usuario/Index");
            }
            ViewBag.Tipos = cuTipo.ListarTipos();
            ViewBag.listaPlantas = cu.BuscarPorNombre(nombre);
            return View("Index");
        }

        public IActionResult BuscarPorTipo(int idTipo)
        {
            if (HttpContext.Session.GetString("logeado") != "1")
            {
                return Redirect("/Usuario/Index");
            }
            ViewBag.Tipos = cuTipo.ListarTipos();
            ViewBag.listaPlantas = cu.BuscarPorTipo(idTipo);
            return View("Index");
        }

        public IActionResult BuscarPorAmbiente(string ambiente)
        {
            if (HttpContext.Session.GetString("logeado") != "1")
            {
                return Redirect("/Usuario/Index");
            }
            ViewBag.Tipos = cuTipo.ListarTipos();
            ViewBag.listaPlantas = cu.BuscarPorAmbiente(ambiente);
            return View("Index");
        }

        public IActionResult BuscarPorAltura(int alturaMax, int alturaMin)
        {
            if (HttpContext.Session.GetString("logeado") != "1")
            {
                return Redirect("/Usuario/Index");
            }
                if (alturaMax == 0) alturaMax = int.MaxValue;
                ViewBag.Tipos = cuTipo.ListarTipos();
                ViewBag.listaPlantas = cu.BuscarPorAltura(alturaMax, alturaMin);
                return View("Index");
        }
    }
}
