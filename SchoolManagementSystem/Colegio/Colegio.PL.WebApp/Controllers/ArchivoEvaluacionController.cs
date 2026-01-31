using Colegio.BL.BE;
using Colegio.DL.DALC;
using Colegio.PL.WebApp.Filters;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace Colegio.PL.WebApp.Controllers
{
    [RolAuthorize("Administrador")]
    public class ArchivoEvaluacionController : Controller
    {
        private readonly ArchivoEvaluacionDALC _archivoDALC;

        public ArchivoEvaluacionController()
        {
            _archivoDALC = new ArchivoEvaluacionDALC();
        }

        public IActionResult Index()
        {
            var lista = _archivoDALC.listarArchivosEvaluacion();
            return View(lista);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(ArchivoEvaluacionBE archivoBE)
        {
            if (ModelState.IsValid)
            {
                int nuevoID = _archivoDALC.insertarArchivoEvaluacion(archivoBE);
                if (nuevoID > 0)
                {
                    TempData["Success"] = "Archivo registrado correctamente.";
                    return RedirectToAction("Index");
                }
                TempData["Error"] = "Error al registrar el archivo.";
            }
            return View(archivoBE);
        }

        public IActionResult Edit(int id)
        {
            var archivo = _archivoDALC.listarArchivosEvaluacion()
                .FirstOrDefault(a => a.IdArchivo == id);

            if (archivo == null)
                return NotFound();

            return View(archivo);
        }

        [HttpPost]
        public IActionResult Edit(ArchivoEvaluacionBE archivoBE)
        {
            if (!ModelState.IsValid)
                return View(archivoBE);

            bool actualizado = _archivoDALC.actualizarArchivoEvaluacion(archivoBE);
            if (actualizado)
            {
                TempData["Success"] = "Archivo actualizado correctamente.";
                return RedirectToAction("Index");
            }

            TempData["Error"] = "Error al actualizar el archivo.";
            return View(archivoBE);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            _archivoDALC.eliminarArchivoEvaluacion(id);
            TempData["Success"] = "Archivo eliminado correctamente.";
            return RedirectToAction("Index");
        }
    }
}
