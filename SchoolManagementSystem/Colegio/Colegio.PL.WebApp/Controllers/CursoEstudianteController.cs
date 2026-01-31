using Colegio.BL.BE;
using Colegio.DL.DALC;
using Colegio.PL.WebApp.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Colegio.PL.WebApp.Controllers
{
    [RolAuthorize("Administrador")]
    public class CursoEstudianteController : Controller
    {
        private readonly CursoEstudianteDALC _cursoEstudianteDALC;
        private readonly CursoDALC _cursoDALC;
        private readonly EstudianteDALC _estudianteDALC;

        public CursoEstudianteController()
        {
            _cursoEstudianteDALC = new CursoEstudianteDALC();
            _cursoDALC = new CursoDALC();
            _estudianteDALC = new EstudianteDALC();
        }

        // Acción: Index (listar relaciones curso-estudiante)
        public IActionResult Index()
        {
            var lista = _cursoEstudianteDALC.listarCursosEstudiante();
            return View(lista);
        }

        // Acción: Create (formulario para asignar estudiante a curso)
        public IActionResult Create()
        {
            CargarCombos();
            return View(new CursoEstudianteBE());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CursoEstudianteBE cursoEstudianteBE)
        {
            if (ModelState.IsValid)
            {
                var filas = _cursoEstudianteDALC.insertarCursoEstudiante(cursoEstudianteBE);
                if (filas > 0)
                {
                    TempData["Success"] = "Estudiante asignado correctamente al curso.";
                    return RedirectToAction(nameof(Index));
                }
                TempData["Error"] = "Ocurrió un error al asignar el estudiante.";
            }

            // Si hay error, volvemos a cargar combos
            CargarCombos();
            return View(cursoEstudianteBE);
        }

        // Acción: Delete (quitar estudiante de curso)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int idCurso, int idEstudiante)
        {
            bool eliminado = _cursoEstudianteDALC.eliminarCursoEstudiante(idCurso, idEstudiante);
            if (eliminado)
            {
                TempData["Success"] = "Estudiante eliminado del curso correctamente.";
            }
            else
            {
                TempData["Error"] = "Ocurrió un error al eliminar el estudiante del curso.";
            }

            return RedirectToAction(nameof(Index));
        }

        // Método privado para cargar combos de cursos y estudiantes
        private void CargarCombos()
        {
            // Cursos
            var cursosRaw = _cursoDALC.listarCursos() ?? new List<CursoBE>();
            ViewBag.Cursos = cursosRaw
                .Select(c => new SelectListItem
                {
                    Value = c.cursoID.ToString(),
                    Text = c.nombre
                })
                .ToList();

            // Estudiantes con nombre completo
            var estudiantesRaw = _estudianteDALC.listarEstudiantes() ?? new List<EstudianteBE>();
            ViewBag.Estudiantes = estudiantesRaw
                .Where(e => e != null && e.usuariosBE != null)
                .Select(e => new SelectListItem
                {
                    Value = e.estudianteID.ToString(),
                    Text = $"{e.usuariosBE.nombres} {e.usuariosBE.apellidos}"
                })
                .ToList();
        }
    }
}
