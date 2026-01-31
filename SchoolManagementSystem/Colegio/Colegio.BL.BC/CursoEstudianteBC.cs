using Colegio.BL.BE;
using Colegio.DL.DALC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Colegio.BL.BC
{
    public class CursoEstudianteBC
    {
        public CursoEstudianteDALC cursoEstudianteDALC = new CursoEstudianteDALC();

        public List<CursoEstudianteBE> listarCursosEstudiante()
        {
            return cursoEstudianteDALC.listarCursosEstudiante();
        }

        public int insertarCursoEstudiante(CursoEstudianteBE cursoEstudianteBE)
        {
            return cursoEstudianteDALC.insertarCursoEstudiante(cursoEstudianteBE);
        }

        public bool eliminarCursoEstudiante(int idCurso, int idEstudiante)
        {
            return cursoEstudianteDALC.eliminarCursoEstudiante(idCurso, idEstudiante);
        }
    }
}
