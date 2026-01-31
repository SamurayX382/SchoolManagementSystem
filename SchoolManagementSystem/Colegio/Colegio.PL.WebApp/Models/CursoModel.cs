using Colegio.BL.BC;
using Colegio.BL.BE;

namespace Colegio.PL.WebApp.Models
{
    public class CursoModel
    {
        public CursoBC cursoBC = new CursoBC();
        public CursoModel() { }

        public List<CursoBE> listarCursos()
        {
            return cursoBC.listarCursos();
        }

        public int insertarCurso(CursoBE cursoBE)
        {
            return cursoBC.insertarCurso(cursoBE);
        }

        public bool eliminarCurso(int cursoID)
        {
            return cursoBC.eliminarCurso(cursoID);
        }

        public bool actualizarCurso(CursoBE cursoBE)
        {
            return cursoBC.actualizarCurso(cursoBE);
        }
    }
}
