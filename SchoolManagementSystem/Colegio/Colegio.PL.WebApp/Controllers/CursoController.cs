using Colegio.BL.BE;
using Colegio.DL.DALC;
using Colegio.PL.WebApp.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Colegio.PL.WebApp.Controllers
{
    [RolAuthorize("Administrador")]
    public class CursoController : Controller
    {
        private readonly CursoDALC _cursoDALC;

        public CursoController()
        {
            _cursoDALC = new CursoDALC();
        }

        // Acción: Index (listar cursos)
        public IActionResult Index()
        {
            var listaCursos = _cursoDALC.listarCursos();
            return View(listaCursos);
        }

        // Acción: Create (agregar nuevo curso)
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(CursoBE cursoBE)
        {
            if (ModelState.IsValid)
            {
                int nuevoID = _cursoDALC.insertarCurso(cursoBE);
                if (nuevoID > 0)
                {
                    TempData["Success"] = "Curso registrado correctamente.";
                    return RedirectToAction("Index");
                }
                else
                {
                    TempData["Error"] = "Ocurrió un error al registrar el curso.";
                }
            }
            return View(cursoBE);
        }

        // Acción: Edit (actualizar curso existente)
        public IActionResult Edit(int id)
        {
            var curso = _cursoDALC.listarCursos().FirstOrDefault(c => c.cursoID == id);
            if (curso == null)
            {
                return NotFound();
            }
            return View(curso);
        }

        [HttpPost]
        public IActionResult Edit(CursoBE cursoBE)
        {
            if (!ModelState.IsValid)
            {
                return View(cursoBE);
            }

            bool actualizado = _cursoDALC.actualizarCurso(cursoBE);
            if (actualizado)
            {
                TempData["Success"] = "Curso actualizado correctamente.";
                return RedirectToAction("Index");
            }

            TempData["Error"] = "Ocurrió un error al actualizar el curso.";
            return View(cursoBE);

        }

        // Acción: Delete (eliminar curso)
        [HttpPost]
        public IActionResult Delete(int id)
        {
            try
            {
                _cursoDALC.eliminarCurso(id);
                TempData["Success"] = "El curso fue eliminado correctamente.";
            }
            catch
            {
                TempData["Error"] = "Ocurrió un error al eliminar el banner.";
            }
            return RedirectToAction("Index");
        }
    }
}
