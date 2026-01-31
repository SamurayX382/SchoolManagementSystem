using Colegio.BL.BE;
using Colegio.DL.DALC;
using Colegio.PL.WebApp.Filters;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace Colegio.PL.WebApp.Controllers
{
    [RolAuthorize("Administrador")]
    public class EvaluacionController : Controller
    {
        private readonly EvaluacionDALC _evaluacionDALC;

        public EvaluacionController()
        {
            _evaluacionDALC = new EvaluacionDALC();
        }

        public IActionResult Index()
        {
            var lista = _evaluacionDALC.listarEvaluaciones();
            return View(lista);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(EvaluacionBE evaluacionBE)
        {
            if (ModelState.IsValid)
            {
                int nuevoID = _evaluacionDALC.insertarEvaluacion(evaluacionBE);
                if (nuevoID > 0)
                {
                    TempData["Success"] = "Evaluación registrada correctamente.";
                    return RedirectToAction("Index");
                }
                TempData["Error"] = "Error al registrar la evaluación.";
            }
            return View(evaluacionBE);
        }

        public IActionResult Edit(int id)
        {
            var evaluacion = _evaluacionDALC.listarEvaluaciones()
                .FirstOrDefault(e => e.evaluacionID == id);

            if (evaluacion == null)
                return NotFound();

            return View(evaluacion);
        }

        [HttpPost]
        public IActionResult Edit(EvaluacionBE evaluacionBE)
        {
            if (!ModelState.IsValid)
                return View(evaluacionBE);

            bool actualizado = _evaluacionDALC.actualizarEvaluacion(evaluacionBE);
            if (actualizado)
            {
                TempData["Success"] = "Evaluación actualizada correctamente.";
                return RedirectToAction("Index");
            }

            TempData["Error"] = "Error al actualizar la evaluación.";
            return View(evaluacionBE);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            _evaluacionDALC.eliminarEvaluacion(id);
            TempData["Success"] = "Evaluación eliminada correctamente.";
            return RedirectToAction("Index");
        }
    }
}
