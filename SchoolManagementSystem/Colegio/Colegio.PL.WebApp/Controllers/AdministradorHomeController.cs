using Colegio.DL.DALC;
using Colegio.PL.WebApp.Filters;
using Colegio.PL.WebApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace Colegio.PL.WebApp.Controllers
{
    [RolAuthorize("Administrador")]
    public class AdministradorHomeController : Controller
    {
        private readonly BannerModel _bannerModel;

        public AdministradorHomeController()
        {
            _bannerModel = new BannerModel();
        }

        // Acción: Inicio
        public IActionResult Inicio()
        {
            var listaBanners = _bannerModel.listarBanner();
            return View(listaBanners);
        }

        // Acción: Gestión
        public IActionResult Gestion()
        {
            // Aquí luego mostraremos las tarjetas de gestión
            return View();
        }

        // Acción: Perfil
        public IActionResult Perfil()
        {
            var usuarioID = HttpContext.Session.GetInt32("UsuarioID");
            if (usuarioID == null)
            {
                TempData["Error"] = "No se pudo obtener el perfil del administrador.";
                return RedirectToAction("Inicio");
            }

            var usuarioDALC = new UsuarioDALC();
            var administradorDALC = new AdministradorDALC();

            var usuario = usuarioDALC.obtenerUsuarioPorID(usuarioID.Value);
            var administrador = administradorDALC.obtenerAdministradorPorID(usuarioID.Value);

            if (usuario == null || administrador == null)
            {
                TempData["Error"] = "No se encontró el perfil del administrador.";
                return RedirectToAction("Inicio");
            }

            ViewBag.Usuario = usuario;
            ViewBag.Administrador = administrador;

            return View();
        }

        // Acción: Cerrar Sesión
        public IActionResult CerrarSesion()
        {
            // Limpiamos la sesión
            HttpContext.Session.Clear();

            // Redirigimos al Login
            return RedirectToAction("Index", "Login");
        }
    }
}
