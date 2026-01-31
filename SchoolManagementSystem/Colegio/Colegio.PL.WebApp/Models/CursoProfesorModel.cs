using Colegio.BL.BC;
using Colegio.BL.BE;

namespace Colegio.PL.WebApp.Models
{
    public class CursoProfesorModel
    {
        public CursoProfesorBC cursoProfesorBC = new CursoProfesorBC();
        public CursoProfesorModel() { }

        public List<CursoProfesorBE> listarCursosProfesor()
        {
            return cursoProfesorBC.listarCursosProfesor();
        }

        public int insertarCursoProfesor(CursoProfesorBE cursoProfesorBE)
        {
            return cursoProfesorBC.insertarCursoProfesor(cursoProfesorBE);
        }

        public bool eliminarCursoProfesor(int idCurso, int idProfesor)
        {
            return cursoProfesorBC.eliminarCursoProfesor(idCurso, idProfesor);
        }
    }
}
