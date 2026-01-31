using Colegio.BL.BE;
using Colegio.DL.DALC;
using System.Collections.Generic;

namespace Colegio.BL.BC
{
    public class NotaBC
    {
        private readonly NotaDALC notaDALC = new NotaDALC();

        public List<NotaBE> listarNotas() => notaDALC.listarNotas();
        public int insertarNota(NotaBE notaBE) => notaDALC.insertarNota(notaBE);
        public bool actualizarNota(NotaBE notaBE) => notaDALC.actualizarNota(notaBE);
        public bool eliminarNota(int idNota) => notaDALC.eliminarNota(idNota);

        public List<NotaBE> listarNotasPorAlumno(int idEstudiante) => notaDALC.listarNotasPorAlumno(idEstudiante);
        public List<NotaBE> listarNotasPorCurso(int idCurso, int idProfesor) => notaDALC.listarNotasPorCurso(idCurso, idProfesor);
    }
}
