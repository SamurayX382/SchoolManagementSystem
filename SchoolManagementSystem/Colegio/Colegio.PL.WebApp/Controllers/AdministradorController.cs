using Colegio.BL.BE;
using Colegio.DL.DALC;
using Colegio.PL.WebApp.Filters;
using Colegio.PL.WebApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace Colegio.PL.WebApp.Controllers
{
    [RolAuthorize("Administrador")]
    public class AdministradorController : Controller
    {
        private readonly AdministradorDALC _administradorDALC;

        public AdministradorController()
        {
            _administradorDALC = new AdministradorDALC();
        }

        // Acción: Index (listar administradores)
        public IActionResult Index()
        {
            var listaAdministradores = _administradorDALC.listarAdministradores();
            return View(listaAdministradores);
        }

        // Acción: Create (agregar nuevo administrador)
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(AdministradorBE administradorBE)
        {
            if (ModelState.IsValid)
            {
                int nuevoID = _administradorDALC.insertarAdministrador(administradorBE);
                if (nuevoID > 0)
                {
                    TempData["Success"] = "Administrador registrado correctamente.";
                    return RedirectToAction("Index");
                }
                else
                {
                    TempData["Error"] = "Ocurrió un error al registrar el administrador.";
                }
            }
            return View(administradorBE);
        }

        // Acción: Edit (actualizar administrador existente)
        public IActionResult Edit(int id)
        {
            var administrador = _administradorDALC.listarAdministradores()
                                .FirstOrDefault(a => a.administradorID == id);
            if (administrador == null)
            {
                return NotFound();
            }
            return View(administrador);
        }

        [HttpPost]
        public IActionResult Edit(AdministradorBE administradorBE)
        {
            if (!ModelState.IsValid)
            {
                return View(administradorBE);
            }

            bool actualizado = _administradorDALC.actualizarAdministrador(administradorBE);
            if (actualizado)
            {
                TempData["Success"] = "Administrador actualizado correctamente.";
                return RedirectToAction("Index");
            }

            TempData["Error"] = "Ocurrió un error al actualizar el administrador.";
            return View(administradorBE);
        }

        // Acción: Delete (eliminar administrador)
        [HttpPost]
        public IActionResult Delete(int id)
        {
            try
            {
                _administradorDALC.eliminarAdministrador(id);
                TempData["Success"] = "El administrador fue eliminado correctamente.";
            }
            catch
            {
                TempData["Error"] = "Ocurrió un error al eliminar el administrador.";
            }
            return RedirectToAction("Index");
        }

    }
}
