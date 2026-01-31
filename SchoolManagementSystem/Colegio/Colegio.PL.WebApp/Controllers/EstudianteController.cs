using Colegio.BL.BE;
using Colegio.DL.DALC;
using Colegio.PL.WebApp.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Colegio.PL.WebApp.Controllers
{
    [RolAuthorize("Administrador")]
    public class EstudianteController : Controller
    {
        private readonly EstudianteDALC _estudianteDALC;

        public EstudianteController()
        {
            _estudianteDALC = new EstudianteDALC();
        }

        // Método privado para generar matrícula de 6 dígitos
        private string GenerarMatricula()
        {
            Random rnd = new Random();
            return rnd.Next(100000, 999999).ToString(); // siempre 6 dígitos
        }

        // Acción: Index (listar estudiantes)
        public IActionResult Index()
        {
            var listaEstudiantes = _estudianteDALC.listarEstudiantes();
            return View(listaEstudiantes);
        }

        // Acción: Create (agregar nuevo estudiante)
        public IActionResult Create()
        {
            var estudiante = new EstudianteBE
            {
                matricula = GenerarMatricula() // autocompleta matrícula
            };
            return View(estudiante);
        }

        [HttpPost]
        public IActionResult Create(EstudianteBE estudianteBE)
        {
            if (ModelState.IsValid)
            {
                estudianteBE.usuariosBE.rol = Rol.Estudiante;
                int nuevoID = _estudianteDALC.insertarEstudiante(estudianteBE);
                if (nuevoID > 0)
                {
                    TempData["Success"] = "Estudiante registrado correctamente.";
                    return RedirectToAction("Index");
                }
                else
                {
                    TempData["Error"] = "Ocurrió un error al registrar el estudiante.";
                }
            }
            return View(estudianteBE);
        }

        // Acción: Edit (actualizar estudiante existente)
        public IActionResult Edit(int id)
        {
            var estudiante = _estudianteDALC.listarEstudiantes()
                                .FirstOrDefault(e => e.estudianteID == id);
            if (estudiante == null)
            {
                return NotFound();
            }
            return View(estudiante);
        }

        [HttpPost]
        public IActionResult Edit(EstudianteBE estudianteBE)
        {
            if (!ModelState.IsValid)
            {
                return View(estudianteBE);
            }

            // Reforzar matrícula original para evitar manipulación desde el navegador
            var original = _estudianteDALC.listarEstudiantes()
                .FirstOrDefault(e => e.estudianteID == estudianteBE.estudianteID);

            if (original != null)
            {
                estudianteBE.matricula = original.matricula;
            }

            bool actualizado = _estudianteDALC.actualizarEstudiante(estudianteBE);
            if (actualizado)
            {
                TempData["Success"] = "Estudiante actualizado correctamente.";
                return RedirectToAction("Index");
            }

            TempData["Error"] = "Ocurrió un error al actualizar el estudiante.";
            return View(estudianteBE);
        }

        // Acción: Delete (eliminar estudiante)
        [HttpPost]
        public IActionResult Delete(int id)
        {
            try
            {
                _estudianteDALC.eliminarEstudiante(id);
                TempData["Success"] = "El estudiante fue eliminado correctamente.";
            }
            catch
            {
                TempData["Error"] = "Ocurrió un error al eliminar el estudiante.";
            }
            return RedirectToAction("Index");
        }

    }
}
