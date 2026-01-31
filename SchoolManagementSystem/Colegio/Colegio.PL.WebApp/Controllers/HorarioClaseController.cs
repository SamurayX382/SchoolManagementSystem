using Colegio.BL.BE;
using Colegio.DL.DALC;
using Colegio.PL.WebApp.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Colegio.PL.WebApp.Controllers
{
    [RolAuthorize("Administrador")]
    public class HorarioClaseController : Controller
    {
        private readonly HorarioClaseDALC _horarioDALC;
        private readonly CursoDALC _cursoDALC;
        private readonly AulaDALC _aulaDALC;

        public HorarioClaseController()
        {
            _horarioDALC = new HorarioClaseDALC();
            _cursoDALC = new CursoDALC();
            _aulaDALC = new AulaDALC();
        }

        // Acción: Index (listar horarios)
        public IActionResult Index()
        {
            var listaHorarios = _horarioDALC.listarHorarios();
            return View(listaHorarios);
        }

        // Acción: Create (formulario)
        public IActionResult Create()
        {
            ViewBag.Cursos = _cursoDALC.listarCursos();
            ViewBag.Aulas = _aulaDALC.listarAulas();
            return View(new HorarioClaseBE());
        }

        [HttpPost]
        public IActionResult Create(HorarioClaseBE horarioBE)
        {
            ViewBag.Cursos = _cursoDALC.listarCursos();
            ViewBag.Aulas = _aulaDALC.listarAulas();

            ModelState.Remove("nombreCurso");
            ModelState.Remove("nombreAula");

            if (ModelState.IsValid)
            {
                int nuevoID = _horarioDALC.insertarHorario(horarioBE);
                if (nuevoID > 0)
                {
                    TempData["Success"] = "Horario registrado correctamente.";
                    return RedirectToAction("Index");
                }
                else
                {
                    TempData["Error"] = "Ocurrió un error al registrar el horario.";
                }
            }

            return View(horarioBE);
        }

        // Acción: Edit (formulario)
        public IActionResult Edit(int id)
        {
            var horario = _horarioDALC.listarHorarios()
                .FirstOrDefault(h => h.horarioID == id);

            if (horario == null)
            {
                return NotFound();
            }

            ViewBag.Cursos = _cursoDALC.listarCursos();
            ViewBag.Aulas = _aulaDALC.listarAulas();

            return View(horario);
        }

        [HttpPost]
        public IActionResult Edit(HorarioClaseBE horarioBE)
        {
            ViewBag.Cursos = _cursoDALC.listarCursos();
            ViewBag.Aulas = _aulaDALC.listarAulas();

            ModelState.Remove("nombreCurso");
            ModelState.Remove("nombreAula");

            if (!ModelState.IsValid)
            {
                return View(horarioBE);
            }

            bool actualizado = _horarioDALC.actualizarHorario(horarioBE);
            if (actualizado)
            {
                TempData["Success"] = "Horario actualizado correctamente.";
                return RedirectToAction("Index");
            }

            TempData["Error"] = "Ocurrió un error al actualizar el horario.";
            return View(horarioBE);
        }

        // Acción: Delete
        [HttpPost]
        public IActionResult Delete(int id)
        {
            try
            {
                _horarioDALC.eliminarHorario(id);
                TempData["Success"] = "El horario fue eliminado correctamente.";
            }
            catch
            {
                TempData["Error"] = "Ocurrió un error al eliminar el horario.";
            }

            return RedirectToAction("Index");
        }

    }
}
