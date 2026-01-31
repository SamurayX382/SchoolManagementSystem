using Colegio.BL.BE;
using Colegio.DL.DALC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Colegio.BL.BC
{
    public class ArchivoEvaluacionBC
    {
        public ArchivoEvaluacionDALC archivoEvaluacionDALC = new ArchivoEvaluacionDALC();

        public List<ArchivoEvaluacionBE> listarArchivosEvaluacionBE()
        {
            return archivoEvaluacionDALC.listarArchivosEvaluacion();
        }

        public int insertarArchivoEvaluacion(ArchivoEvaluacionBE archivoEvaluacionBE)
        {
            return archivoEvaluacionDALC.insertarArchivoEvaluacion(archivoEvaluacionBE);
        }

        public bool eliminarArchivoEvaluacion(int idArchivo)
        {
            return archivoEvaluacionDALC.eliminarArchivoEvaluacion(idArchivo);
        }

        public bool actualizarArchivoEvaluacion(ArchivoEvaluacionBE archivoEvaluacionBE)
        {
            return archivoEvaluacionDALC.actualizarArchivoEvaluacion(archivoEvaluacionBE);
        }
    }
}
