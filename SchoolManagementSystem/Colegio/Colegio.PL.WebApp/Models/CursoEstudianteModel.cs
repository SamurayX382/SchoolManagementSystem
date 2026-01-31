using Colegio.BL.BC;
using Colegio.BL.BE;

namespace Colegio.PL.WebApp.Models
{
    public class CursoEstudianteModel
    {
        public CursoEstudianteBC cursoEstudianteBC = new CursoEstudianteBC();
        public CursoEstudianteModel() { }

        public List<CursoEstudianteBE> listarCursosEstudiante()
        {
            return cursoEstudianteBC.listarCursosEstudiante();
        }

        public int insertarCursoEstudiante(CursoEstudianteBE cursoEstudianteBE)
        {
            return cursoEstudianteBC.insertarCursoEstudiante(cursoEstudianteBE);
        }

        public bool eliminarCursoEstudiante(int idCurso, int idEstudiante)
        {
            return cursoEstudianteBC.eliminarCursoEstudiante(idCurso, idEstudiante);
        }

    }
}
