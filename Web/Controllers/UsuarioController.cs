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
using Dominio;

namespace Web.Controllers
{
    public class UsuarioController : Controller
    {
        private IRepositorioUsuario repo;
        private CasosUsoUsuario cu;

        public UsuarioController(IRepositorioUsuario pRepo, CasosUsoUsuario pCU)
        {
            this.repo = pRepo;
            this.cu = pCU;
        }
        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("logeado") == "1")
            {
                return Redirect("/Planta/Index");
            }
            return View();
        }
        [HttpGet]
        public IActionResult Login()
        {
            if (HttpContext.Session.GetString("logeado") == "1")
            {
                return Redirect("/Planta/Index");
            }
            return View();
        }
        public IActionResult precargarUsuarios()
        {
            cu.precargarUsuarios();
            return View("Index");
        }
        [HttpPost]
        public IActionResult Login(string mail, string password)
        {
            if (HttpContext.Session.GetString("logeado") == "1")
            {
                return Redirect("/Planta/Index");
            }
            if (cu.ChequearPorMailYPass(mail, password))
            {
                HttpContext.Session.SetString("logeado","1");
                return Redirect("/Planta/Index");
            }
            ViewBag.Mensaje = "Usuario o contraseña incorrectos.";
            return View("index");
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            HttpContext.Session.SetString("logeado", "0");
            return Redirect("/Usuario/index");
        }
    }
}
