using Colegio.BL.BE;
using Colegio.DL.DALC;
using Colegio.PL.WebApp.Filters;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace Colegio.PL.WebApp.Controllers
{
    [RolAuthorize("Administrador")]
    public class AsistenciaController : Controller
    {
        private readonly AsistenciaDALC _asistenciaDALC;

        public AsistenciaController()
        {
            _asistenciaDALC = new AsistenciaDALC();
        }

        public IActionResult Index()
        {
            var lista = _asistenciaDALC.listarAsistencias();
            return View(lista);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(AsistenciaBE asistenciaBE)
        {
            if (ModelState.IsValid)
            {
                int nuevoID = _asistenciaDALC.insertarAsistencia(asistenciaBE);
                if (nuevoID > 0)
                {
                    TempData["Success"] = "Asistencia registrada correctamente.";
                    return RedirectToAction("Index");
                }
                TempData["Error"] = "Error al registrar la asistencia.";
            }
            return View(asistenciaBE);
        }

        public IActionResult Edit(int id)
        {
            var asistencia = _asistenciaDALC.listarAsistencias()
                .FirstOrDefault(a => a.asistenciaID == id);

            if (asistencia == null)
                return NotFound();

            return View(asistencia);
        }

        [HttpPost]
        public IActionResult Edit(AsistenciaBE asistenciaBE)
        {
            if (!ModelState.IsValid)
                return View(asistenciaBE);

            bool actualizado = _asistenciaDALC.actualizarAsistencia(asistenciaBE);
            if (actualizado)
            {
                TempData["Success"] = "Asistencia actualizada correctamente.";
                return RedirectToAction("Index");
            }

            TempData["Error"] = "Error al actualizar la asistencia.";
            return View(asistenciaBE);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            _asistenciaDALC.eliminarAsistencia(id);
            TempData["Success"] = "Asistencia eliminada correctamente.";
            return RedirectToAction("Index");
        }
    }
}
