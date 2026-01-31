using Colegio.BL.BE;
using Colegio.DL.DALC;
using Colegio.PL.WebApp.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.Linq;

namespace Colegio.PL.WebApp.Controllers
{
    [RolAuthorize("Administrador")]
    public class CursoProfesorController : Controller
    {
        private readonly CursoProfesorDALC _cursoProfesorDALC;
        private readonly CursoDALC _cursoDALC;
        private readonly ProfesorDALC _profesorDALC;

        public CursoProfesorController()
        {
            _cursoProfesorDALC = new CursoProfesorDALC();
            _cursoDALC = new CursoDALC();
            _profesorDALC = new ProfesorDALC();
        }

        // Acción: Index (listar relaciones curso-profesor)
        public IActionResult Index()
        {
            var lista = _cursoProfesorDALC.listarCursosProfesor();
            return View(lista);
        }

        // Acción: Create (formulario para asignar profesor a curso)
        public IActionResult Create()
        {
            CargarCombos();
            return View(new CursoProfesorBE());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CursoProfesorBE cursoProfesorBE)
        {
            if (ModelState.IsValid)
            {
                var filas = _cursoProfesorDALC.insertarCursoProfesor(cursoProfesorBE);
                if (filas > 0)
                {
                    TempData["Success"] = "Profesor asignado correctamente al curso.";
                    return RedirectToAction(nameof(Index));
                }
                TempData["Error"] = "Ocurrió un error al asignar el profesor.";
            }

            CargarCombos();
            return View(cursoProfesorBE);
        }

        // Acción: Delete (quitar profesor de curso)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int idCurso, int idProfesor)
        {
            bool eliminado = _cursoProfesorDALC.eliminarCursoProfesor(idCurso, idProfesor);
            if (eliminado)
            {
                TempData["Success"] = "Profesor eliminado del curso correctamente.";
            }
            else
            {
                TempData["Error"] = "Ocurrió un error al eliminar el profesor del curso.";
            }

            return RedirectToAction(nameof(Index));
        }

        // Método privado para cargar combos de cursos y profesores
        private void CargarCombos()
        {
            var cursosRaw = _cursoDALC.listarCursos() ?? new List<CursoBE>();
            ViewBag.Cursos = cursosRaw
                .Select(c => new SelectListItem
                {
                    Value = c.cursoID.ToString(),
                    Text = c.nombre
                })
                .ToList();

            var profesoresRaw = _profesorDALC.listarProfesores() ?? new List<ProfesorBE>();
            ViewBag.Profesores = profesoresRaw
                .Where(p => p != null && p.usuariosBE != null)
                .Select(p => new SelectListItem
                {
                    Value = p.profesorID.ToString(),
                    Text = $"{p.usuariosBE.nombres} {p.usuariosBE.apellidos}"
                })
                .ToList();
        }
    }
}
