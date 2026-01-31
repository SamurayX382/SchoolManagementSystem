using Colegio.BL.BE;
using Colegio.DL.DALC;
using System.Collections.Generic;

namespace Colegio.BL.BC
{
    public class CursoProfesorBC
    {
        private readonly CursoProfesorDALC cursoProfesorDALC = new CursoProfesorDALC();

        public List<CursoProfesorBE> listarCursosProfesor()
        {
            return cursoProfesorDALC.listarCursosProfesor();
        }

        public List<CursoProfesorBE> listarCursosPorProfesor(int idProfesor)
        {
            return cursoProfesorDALC.listarCursosPorProfesor(idProfesor);
        }

        public int insertarCursoProfesor(CursoProfesorBE cursoProfesorBE)
        {
            return cursoProfesorDALC.insertarCursoProfesor(cursoProfesorBE);
        }

        public bool eliminarCursoProfesor(int idCurso, int idProfesor)
        {
            return cursoProfesorDALC.eliminarCursoProfesor(idCurso, idProfesor);
        }
    }
}
