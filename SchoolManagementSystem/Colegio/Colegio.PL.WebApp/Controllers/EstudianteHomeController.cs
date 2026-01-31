using Colegio.DL.DALC;
using Colegio.PL.WebApp.Filters;
using Colegio.PL.WebApp.Models;
using Colegio.BL.BC;
using Colegio.BL.BE;
using Microsoft.AspNetCore.Mvc;

namespace Colegio.PL.WebApp.Controllers
{
    [RolAuthorize("Estudiante")]
    public class EstudianteHomeController : Controller
    {
        private readonly BannerModel _bannerModel;
        private readonly EstudianteDALC _estudianteDALC;
        private readonly CursoDALC _cursoDALC;
        private readonly NotaDALC _notaDALC;
        private readonly ProfesorDALC _profesorDALC;
        private readonly EvaluacionDALC _evaluacionDALC;
        public EstudianteHomeController()
        {
            _bannerModel = new BannerModel();
            _estudianteDALC = new EstudianteDALC();
            _cursoDALC = new CursoDALC();
            _notaDALC = new NotaDALC();
            _profesorDALC = new ProfesorDALC();
            _evaluacionDALC = new EvaluacionDALC();
        }

        // Acción: Inicio
        public IActionResult Inicio()
        {
            var listaBanners = _bannerModel.listarBanner();
            return View(listaBanners);
        }

        // Acción: Cursos del estudiante
        public IActionResult Cursos()
        {
            var usuarioID = HttpContext.Session.GetInt32("UsuarioID");
            if (usuarioID == null)
            {
                TempData["Error"] = "No se pudo obtener los cursos del estudiante.";
                return View(new List<CursoBE>()); // siempre retornar lista vacía
            }

            var estudiante = _estudianteDALC.obtenerEstudiantePorID(usuarioID.Value);
            if (estudiante == null)
            {
                TempData["Error"] = "Estudiante no encontrado.";
                return View(new List<CursoBE>());
            }

            // Traer los cursos asociados al estudiante
            var cursos = _cursoDALC.ListarCursosPorEstudiante(estudiante.estudianteID);
            return View(cursos ?? new List<CursoBE>());
        }

        // Acción: Notas del estudiante
        public IActionResult Notas()
        {
            var usuarioID = HttpContext.Session.GetInt32("UsuarioID");
            if (usuarioID == null)
            {
                TempData["Error"] = "No se pudo obtener los cursos del estudiante.";
                return View(new List<CursoBE>()); // siempre retornar lista vacía
            }

            var estudiante = _estudianteDALC.obtenerEstudiantePorID(usuarioID.Value);
            if (estudiante == null)
            {
                TempData["Error"] = "Estudiante no encontrado.";
                return View(new List<CursoBE>());
            }

            // Traer los cursos asociados al estudiante
            var cursos = _cursoDALC.ListarCursosPorEstudiante(estudiante.estudianteID);
            return View(cursos ?? new List<CursoBE>());
        }

        // Acción: Perfil
        public IActionResult Perfil()
        {
            var usuarioID = HttpContext.Session.GetInt32("UsuarioID");
            if (usuarioID == null)
            {
                TempData["Error"] = "No se pudo obtener el perfil del estudiante.";
                return RedirectToAction("Inicio");
            }

            var usuarioDALC = new UsuarioDALC();
            var estudianteDALC = new EstudianteDALC();

            var usuario = usuarioDALC.obtenerUsuarioPorID(usuarioID.Value);
            var estudiante = estudianteDALC.obtenerEstudiantePorID(usuarioID.Value);

            if (usuario == null || estudiante == null)
            {
                TempData["Error"] = "No se encontró el perfil del estudiante.";
                return RedirectToAction("Inicio");
            }

            ViewBag.Usuario = usuario;
            ViewBag.Estudiante = estudiante;

            return View();
        }

        // Acción: Cerrar Sesión
        public IActionResult CerrarSesion()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Login");
        }

        public IActionResult VerDetalleCurso(int id)
        {
            var curso = _cursoDALC.obtenerCursoPorID(id);
            var profesor = _profesorDALC.obtenerProfesorPorCurso(id);
            var alumnos = _estudianteDALC.listarEstudiantesPorCurso(id);
            var evaluaciones = _evaluacionDALC.listarEvaluacionesPorCurso(id);

            // Aquí traemos el horario/aula del curso
            var horarios = _cursoDALC.listarHorariosPorCurso(id);

            // Si solo quieres mostrar un aula principal, tomamos el primero
            var aula = horarios.FirstOrDefault();

            ViewBag.Profesor = profesor;
            ViewBag.Alumnos = alumnos;
            ViewBag.Evaluaciones = evaluaciones;
            ViewBag.Aula = aula; // 👈 esto alimenta tu vista

            return View(curso);
        }




        public IActionResult ListarAlumnos(int id)
        {
            var alumnos = _estudianteDALC.listarEstudiantesPorCurso(id);
            ViewBag.IdCurso = id;
            return View(alumnos ?? new List<EstudianteBE>());
        }

        public IActionResult VerNotas(int idCurso, int idEstudiante = 0)
        {
            // Si no se pasa idEstudiante, se toma el de la sesión
            if (idEstudiante == 0)
            {
                var usuarioID = HttpContext.Session.GetInt32("UsuarioID");
                var estudianteSesion = _estudianteDALC.obtenerEstudiantePorID(usuarioID.Value);
                idEstudiante = estudianteSesion.estudianteID;
                ViewBag.Estudiante = estudianteSesion;
            }
            else
            {
                var estudiante = _estudianteDALC.obtenerEstudiantePorID(idEstudiante);
                ViewBag.Estudiante = estudiante;
            }

            // Obtener curso y notas
            var curso = _cursoDALC.obtenerCursoPorID(idCurso);
            var notas = _notaDALC.listarNotasPorIdYCurso(idCurso, idEstudiante);

            ViewBag.Curso = curso;

            // Si no hay notas, devolvemos lista vacía
            return View(notas ?? new List<NotaBE>());
        }





    }
}
