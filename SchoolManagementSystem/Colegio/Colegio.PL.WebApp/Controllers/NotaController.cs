using Colegio.BL.BC;
using Colegio.BL.BE;
using Colegio.PL.WebApp.Filters;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace Colegio.PL.WebApp.Controllers
{
    [RolAuthorize("Administrador")]
    public class NotaController : Controller
    {
        private readonly NotaBC _notaBC;

        public NotaController()
        {
            _notaBC = new NotaBC();
        }

        // Listar todas las notas
        public IActionResult Index()
        {
            var lista = _notaBC.listarNotas();
            return View(lista);
        }

        // Crear nueva nota
        public IActionResult Create()
        {
            return View(new NotaBE());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(NotaBE notaBE)
        {
            if (ModelState.IsValid)
            {
                int filas = _notaBC.insertarNota(notaBE);
                if (filas > 0)
                {
                    TempData["Success"] = "Nota registrada correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                TempData["Error"] = "Error al registrar la nota.";
            }
            return View(notaBE);
        }

        // Editar nota
        public IActionResult Edit(int id)
        {
            var nota = _notaBC.listarNotas().FirstOrDefault(n => n.notaID == id);
            if (nota == null)
                return NotFound();

            return View(nota);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(NotaBE notaBE)
        {
            if (!ModelState.IsValid)
                return View(notaBE);

            bool actualizado = _notaBC.actualizarNota(notaBE);
            if (actualizado)
            {
                TempData["Success"] = "Nota actualizada correctamente.";
                return RedirectToAction(nameof(Index));
            }

            TempData["Error"] = "Error al actualizar la nota.";
            return View(notaBE);
        }

        // Eliminar nota
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            bool eliminado = _notaBC.eliminarNota(id);
            if (eliminado)
                TempData["Success"] = "Nota eliminada correctamente.";
            else
                TempData["Error"] = "Error al eliminar la nota.";

            return RedirectToAction(nameof(Index));
        }
    }
}
