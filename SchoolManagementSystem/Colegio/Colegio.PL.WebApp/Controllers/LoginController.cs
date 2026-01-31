using Colegio.BL.BC;
using Colegio.BL.BE;
using Microsoft.AspNetCore.Mvc;

namespace Colegio.PL.WebApp.Controllers
{
    public class LoginController : Controller
    {
        private readonly UsuarioBC usuarioBC = new UsuarioBC();

        [HttpGet]
        public IActionResult Index()
        {
            // Si ya hay sesión activa, redirigir al panel según rol
            var rolSesion = HttpContext.Session.GetString("Rol");
            if (!string.IsNullOrEmpty(rolSesion))
            {
                switch (rolSesion.ToLower())
                {
                    case "estudiante":
                        return RedirectToAction("Inicio", "EstudianteHome");
                    case "profesor":
                        return RedirectToAction("Inicio", "ProfesorHome");
                    case "administrador":
                        return RedirectToAction("Inicio", "AdministradorHome");
                }
            }

            return View(); // si no hay sesión, mostrar login
        }

        [HttpPost]
        public IActionResult Index(string email, string password)
        {
            UsuarioBE usuario = usuarioBC.LoginUsuario(email, password);

            if (usuario != null)
            {
                // Guardamos datos en sesión
                HttpContext.Session.SetInt32("UsuarioID", usuario.usuarioID);
                HttpContext.Session.SetString("Rol", usuario.rol.ToString());

                // Redirigimos según el rol
                switch (usuario.rol)
                {
                    case Rol.Administrador:
                        return RedirectToAction("Inicio", "AdministradorHome");
                    case Rol.Profesor:
                        return RedirectToAction("Inicio", "ProfesorHome");
                    case Rol.Estudiante:
                        return RedirectToAction("Inicio", "EstudianteHome");
                }
            }

            ViewBag.Error = "Credenciales inválidas o usuario inactivo.";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Login");
        }

    }
}
