using Colegio.BL.BE;
using Colegio.DL.DALC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Colegio.BL.BC
{
    public class CursoBC
    {
        public CursoDALC cursoDALC = new CursoDALC();

        public List<CursoBE> listarCursos()
        {
            return cursoDALC.listarCursos();
        }

        public int insertarCurso(CursoBE cursoBE)
        {
            return cursoDALC.insertarCurso(cursoBE);
        }

        public bool eliminarCurso(int cursoID)
        {
            return cursoDALC.eliminarCurso(cursoID);
        }

        public bool actualizarCurso(CursoBE cursoBE)
        {
            return cursoDALC.actualizarCurso(cursoBE);
        }
        
    }
}
