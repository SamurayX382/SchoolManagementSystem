using Colegio.BL.BE;
using Colegio.DL.DALC;
using Colegio.PL.WebApp.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Colegio.PL.WebApp.Controllers
{
    [RolAuthorize("Administrador")]
    public class ProfesorController : Controller
    {
        private readonly ProfesorDALC _profesorDALC;

        public ProfesorController()
        {
            _profesorDALC = new ProfesorDALC();
        }

        // Acción: Index (listar profesores)
        public IActionResult Index()
        {
            var listaProfesores = _profesorDALC.listarProfesores();
            return View(listaProfesores);
        }

        // Acción: Create (agregar nuevo profesor)
        public IActionResult Create()
        {
            var profesor = new ProfesorBE
            {
                usuariosBE = new UsuarioBE() // inicializamos para evitar null
            };
            return View(profesor);
        }

        [HttpPost]
        public IActionResult Create(ProfesorBE profesorBE)
        {
            if (ModelState.IsValid)
            {
                // Asignar rol explícitamente
                profesorBE.usuariosBE.rol = Rol.Profesor;

                int nuevoID = _profesorDALC.insertarProfesor(profesorBE);
                if (nuevoID > 0)
                {
                    TempData["Success"] = "Profesor registrado correctamente.";
                    return RedirectToAction("Index");
                }
                else
                {
                    TempData["Error"] = "Ocurrió un error al registrar el profesor.";
                }
            }
            return View(profesorBE);
        }

        // Acción: Edit (actualizar profesor existente)
        public IActionResult Edit(int id)
        {
            var profesor = _profesorDALC.listarProfesores()
                                .FirstOrDefault(p => p.profesorID == id);
            if (profesor == null)
            {
                return NotFound();
            }
            return View(profesor);
        }

        [HttpPost]
        public IActionResult Edit(ProfesorBE profesorBE)
        {
            if (!ModelState.IsValid)
            {
                return View(profesorBE);
            }

            // Reforzar rol original para evitar manipulación desde el navegador
            var original = _profesorDALC.listarProfesores()
                .FirstOrDefault(p => p.profesorID == profesorBE.profesorID);

            if (original != null)
            {
                profesorBE.usuariosBE.rol = original.usuariosBE.rol;
            }

            bool actualizado = _profesorDALC.actualizarProfesor(profesorBE);
            if (actualizado)
            {
                TempData["Success"] = "Profesor actualizado correctamente.";
                return RedirectToAction("Index");
            }

            TempData["Error"] = "Ocurrió un error al actualizar el profesor.";
            return View(profesorBE);
        }

        // Acción: Delete (eliminar profesor)
        [HttpPost]
        public IActionResult Delete(int id)
        {
            try
            {
                _profesorDALC.eliminarProfesor(id);
                TempData["Success"] = "El profesor fue eliminado correctamente.";
            }
            catch
            {
                TempData["Error"] = "Ocurrió un error al eliminar el profesor.";
            }
            return RedirectToAction("Index");
        }
    }
}
