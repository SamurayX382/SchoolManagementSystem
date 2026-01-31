using Colegio.BL.BE;
using Colegio.DL.DALC;
using Colegio.PL.WebApp.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Colegio.PL.WebApp.Controllers
{
    [RolAuthorize("Administrador")]
    public class AulaController : Controller
    {
        private readonly AulaDALC _aulaDALC;

        public AulaController()
        {
            _aulaDALC = new AulaDALC();
        }

        // Acción: Index (listar aulas)
        public IActionResult Index()
        {
            var listaAulas = _aulaDALC.listarAulas();
            return View(listaAulas);
        }

        // Acción: Create (agregar nueva aula)
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(AulaBE aulaBE)
        {
            if (ModelState.IsValid)
            {
                int nuevoID = _aulaDALC.insertarAula(aulaBE);
                if (nuevoID > 0)
                {
                    TempData["Success"] = "Aula registrada correctamente.";
                    return RedirectToAction("Index");
                }
                else
                {
                    TempData["Error"] = "Ocurrió un error al registrar el aula.";
                }
            }
            return View(aulaBE);
        }

        // Acción: Edit (actualizar aula existente)
        public IActionResult Edit(int id)
        {
            var aula = _aulaDALC.listarAulas().FirstOrDefault(a => a.aulaID == id);
            if (aula == null)
            {
                return NotFound();
            }
            return View(aula);
        }

        [HttpPost]
        public IActionResult Edit(AulaBE aulaBE)
        {
            if (!ModelState.IsValid)
            {
                return View(aulaBE);
            }

            bool actualizado = _aulaDALC.actualizarAula(aulaBE);
            if (actualizado)
            {
                TempData["Success"] = "Aula actualizada correctamente.";
                return RedirectToAction("Index");
            }

            TempData["Error"] = "Ocurrió un error al actualizar el aula.";
            return View(aulaBE);
        }

        // Acción: Delete (eliminar aula)
        [HttpPost]
        public IActionResult Delete(int id)
        {
            try
            {
                _aulaDALC.eliminarAula(id);
                TempData["Success"] = "El aula fue eliminada correctamente.";
            }
            catch
            {
                TempData["Error"] = "Ocurrió un error al eliminar el aula.";
            }
            return RedirectToAction("Index");
        }

    }
}
