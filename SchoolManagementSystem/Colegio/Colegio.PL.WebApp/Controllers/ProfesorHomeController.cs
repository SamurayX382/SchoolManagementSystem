using Colegio.BL.BC;
using Colegio.BL.BE;
using Colegio.DL.DALC;
using Colegio.PL.WebApp.Filters;
using Colegio.PL.WebApp.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Data.SqlClient;

namespace Colegio.PL.WebApp.Controllers
{
    [RolAuthorize("Profesor")]
    public class ProfesorHomeController : Controller
    {
        private readonly BannerModel _bannerModel;
        private readonly ProfesorDALC _profesorDALC;
        private readonly CursoDALC _cursoDALC;
        private readonly NotaDALC _notaDALC;
        private readonly EvaluacionDALC _evaluacionDALC;
        private readonly EstudianteDALC _estudianteDALC;
        private readonly UsuarioDALC _usuarioDALC;

        public ProfesorHomeController()
        {
            _bannerModel = new BannerModel();
            _profesorDALC = new ProfesorDALC();
            _cursoDALC = new CursoDALC();
            _notaDALC = new NotaDALC();
            _estudianteDALC = new EstudianteDALC();
            _evaluacionDALC = new EvaluacionDALC();
            _usuarioDALC = new UsuarioDALC();
        }


        // Acción: Inicio
        public IActionResult Inicio()
        {
            var listaBanners = _bannerModel.listarBanner();
            return View(listaBanners);
        }

        // Acción: Cursos del profesor
        // Acción: Cursos del profesor
        public IActionResult Cursos()
        {
            var usuarioID = HttpContext.Session.GetInt32("UsuarioID");
            if (usuarioID == null)
            {
                TempData["Error"] = "No se pudo obtener los cursos del profesor.";
                return View(new List<CursoProfesorBE>());
            }

            var profesor = _profesorDALC.obtenerProfesorPorID(usuarioID.Value);
            if (profesor == null)
            {
                TempData["Error"] = "Profesor no encontrado.";
                return View(new List<CursoProfesorBE>());
            }

            // Traer solo los cursos del profesor logueado
            var cursos = new CursoProfesorBC().listarCursosPorProfesor(profesor.profesorID);
            return View(cursos ?? new List<CursoProfesorBE>());
        }



        // Acción: Notas de los cursos del profesor
        public IActionResult Notas(int idCurso)
        {
            var usuarioID = HttpContext.Session.GetInt32("UsuarioID");
            if (usuarioID == null)
            {
                TempData["Error"] = "No se pudo obtener las notas.";
                return View(new List<NotaBE>());
            }

            var profesor = _profesorDALC.obtenerProfesorPorID(usuarioID.Value);
            if (profesor == null)
            {
                TempData["Error"] = "Profesor no encontrado.";
                return View(new List<NotaBE>());
            }

            var notas = _notaDALC.listarNotasPorCurso(idCurso, profesor.profesorID);
            return View(notas ?? new List<NotaBE>());
        }

        public int insertarNota(NotaBE notaBE)
        {
            int nuevoID = 0;

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            using (SqlCommand cmd = new SqlCommand("USP_Insertar_Nota", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@IdEvaluacion", notaBE.evaluacionBE.evaluacionID);
                cmd.Parameters.AddWithValue("@IdEstudiante", notaBE.estudianteBE.estudianteID);
                cmd.Parameters.AddWithValue("@PuntajeObtenido", notaBE.puntajeObtenido);
                cmd.Parameters.AddWithValue("@FechaRegistro", notaBE.fechaRegistro);

                con.Open();
                object result = cmd.ExecuteScalar();
                if (result != null)
                    nuevoID = Convert.ToInt32(result);
            }

            return nuevoID;
        }

        public IActionResult RegistroNotas()
        {
            var usuarioID = HttpContext.Session.GetInt32("UsuarioID");
            if (usuarioID == null)
            {
                TempData["Error"] = "No se pudo obtener los cursos del profesor.";
                return View(new List<CursoProfesorBE>());
            }

            var profesor = _profesorDALC.obtenerProfesorPorID(usuarioID.Value);
            if (profesor == null)
            {
                TempData["Error"] = "Profesor no encontrado.";
                return View(new List<CursoProfesorBE>());
            }

            // Traer solo los cursos del profesor logueado
            var cursos = new CursoProfesorBC().listarCursosPorProfesor(profesor.profesorID);
            return View(cursos ?? new List<CursoProfesorBE>());
        }
        public IActionResult ListarAlumnos(int id)
        {
            var usuarioID = HttpContext.Session.GetInt32("UsuarioID");
            if (usuarioID == null)
            {
                TempData["Error"] = "No se pudo obtener el profesor.";
                return RedirectToAction("Cursos");
            }

            var profesor = _profesorDALC.obtenerProfesorPorID(usuarioID.Value);
            if (profesor == null)
            {
                TempData["Error"] = "Profesor no encontrado.";
                return RedirectToAction("Cursos");
            }

            // Traer alumnos inscritos en el curso
            var alumnos = new EstudianteDALC().listarEstudiantesPorCurso(id);

            ViewBag.IdCurso = id;
            return View(alumnos);
        }


        // Acción: Perfil
        public IActionResult Perfil()
        {
            var usuarioID = HttpContext.Session.GetInt32("UsuarioID");
            if (usuarioID == null)
            {
                TempData["Error"] = "No se pudo obtener el perfil del profesor.";
                return RedirectToAction("Inicio");
            }

            var usuarioDALC = new UsuarioDALC();
            var profesorDALC = new ProfesorDALC();

            var usuario = usuarioDALC.obtenerUsuarioPorID(usuarioID.Value);
            var profesor = profesorDALC.obtenerProfesorPorID(usuarioID.Value);

            if (usuario == null || profesor == null)
            {
                TempData["Error"] = "No se encontró el perfil del profesor.";
                return RedirectToAction("Inicio");
            }

            ViewBag.Usuario = usuario;
            ViewBag.Profesor = profesor;

            return View();
        }

        public IActionResult VerDetalle(int id)
        {
            var usuarioID = HttpContext.Session.GetInt32("UsuarioID");
            if (usuarioID == null)
            {
                TempData["Error"] = "No se pudo obtener el profesor.";
                return RedirectToAction("Cursos");
            }

            var profesor = _profesorDALC.obtenerProfesorPorID(usuarioID.Value);
            if (profesor == null)
            {
                TempData["Error"] = "Profesor no encontrado.";
                return RedirectToAction("Cursos");
            }

            // Traer alumnos inscritos en el curso
            var alumnos = new EstudianteDALC().listarEstudiantesPorCurso(id);

            ViewBag.IdCurso = id;
            return View(alumnos);
        }

        public IActionResult CreateNota(int idCurso, int idEstudiante)
        {
            var curso = _cursoDALC.obtenerCursoPorID(idCurso);
            var estudiante = _estudianteDALC.obtenerEstudiantePorID(idEstudiante);

            var nota = new NotaBE
            {
                estudianteBE = new EstudianteBE
                {
                    estudianteID = estudiante.estudianteID,
                    grado = estudiante.grado ?? string.Empty,
                    usuariosBE = estudiante.usuariosBE ?? new UsuarioBE()
                },
                evaluacionBE = new EvaluacionBE
                {
                    cursoBE = new CursoBE
                    {
                        cursoID = curso.cursoID,
                        nombre = curso.nombre,
                        descripcion = curso.descripcion,
                        area = curso.area
                    }
                }
            };

            ViewBag.Evaluaciones = _evaluacionDALC.listarEvaluacionesPorCurso(idCurso);
            return View(nota);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateNota(NotaBE nota)
        {
            if (ModelState.IsValid)
            {
                nota.fechaRegistro = DateTime.Now;
                int nuevoID = _notaDALC.insertarNota(nota);

                if (nuevoID > 0)
                {
                    TempData["Success"] = $"Nota registrada correctamente con ID {nota.notaID}.";
                    return RedirectToAction(nameof(RegistroNotas), new { idCurso = nota.evaluacionBE.cursoBE.cursoID });
                }
                TempData["Error"] = "Error al registrar la nota.";
            }
            else
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors);
                foreach (var error in errors)
                {
                    Console.WriteLine(error.ErrorMessage);
                }
            }

            ViewBag.Evaluaciones = _evaluacionDALC.listarEvaluacionesPorCurso(nota.evaluacionBE.cursoBE.cursoID);
            return View(nota);
        }




        public IActionResult CreateEvaluacion(int idCurso)
        {
            // Obtén el curso completo (incluye nombre, descripcion, area)
            var curso = _cursoDALC.obtenerCursoPorID(idCurso); // implementa esto si no lo tienes

            var evaluacion = new EvaluacionBE
            {
                cursoBE = new CursoBE
                {
                    cursoID = curso.cursoID,
                    nombre = curso.nombre,
                    descripcion = curso.descripcion,
                    area = curso.area
                }
            };

            return View(evaluacion);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateEvaluacion(EvaluacionBE evaluacionBE)
        {
            if (ModelState.IsValid)
            {
                int nuevoID = _evaluacionDALC.insertarEvaluacion(evaluacionBE);
                if (nuevoID > 0)
                {
                    TempData["Success"] = "Evaluación registrada correctamente.";
                    return RedirectToAction(nameof(Evaluaciones), new { idCurso = evaluacionBE.cursoBE.cursoID });
                }
                TempData["Error"] = "Error al registrar la evaluación.";
            }

            ViewBag.IdCurso = evaluacionBE.cursoBE.cursoID;
            return View(evaluacionBE);
        }





        public IActionResult Evaluaciones(int idCurso) { var usuarioID = HttpContext.Session.GetInt32("UsuarioID"); if (usuarioID == null) { TempData["Error"] = "No se pudo obtener el profesor."; return RedirectToAction("Cursos"); } var profesor = _profesorDALC.obtenerProfesorPorID(usuarioID.Value); if (profesor == null) { TempData["Error"] = "Profesor no encontrado."; return RedirectToAction("Cursos"); } var evaluaciones = _evaluacionDALC.listarEvaluacionesPorCurso(idCurso); ViewBag.IdCurso = idCurso; return View(evaluaciones); }

        // Acción: Cerrar Sesión
        public IActionResult CerrarSesion()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Login");
        }
   
    public int insertarEvaluacion(EvaluacionBE evaluacion)
        {
            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            using (SqlCommand cmd = new SqlCommand("USP_Insertar_Evaluacion", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdCurso", evaluacion.cursoBE.cursoID);
                cmd.Parameters.AddWithValue("@Titulo", evaluacion.titulo);
                cmd.Parameters.AddWithValue("@Tipo", evaluacion.tipo);
                cmd.Parameters.AddWithValue("@Fecha", evaluacion.fecha);
                cmd.Parameters.AddWithValue("@PuntajeMaximo", evaluacion.puntajeMaximo);
                cmd.Parameters.AddWithValue("@Porcentaje", evaluacion.porcentaje);

                con.Open();
                return cmd.ExecuteNonQuery(); // debe devolver > 0 si inserta
            }
        }

        public IActionResult VerNotas(int idCurso, int idEstudiante)
        {
            var notas = _notaDALC.listarNotasPorIdYCurso(idCurso, idEstudiante);

            var curso = _cursoDALC.obtenerCursoPorID(idCurso);
            var estudiante = _estudianteDALC.obtenerEstudiantePorID(idEstudiante);

            ViewBag.Curso = curso;
            ViewBag.Estudiante = estudiante;

            return View(notas);
        }

    }
}
