using Colegio.BL.BC;
using Colegio.BL.BE;

namespace Colegio.PL.WebApp.Models
{
    public class ArchivoEvaluacionModel
    {
        public ArchivoEvaluacionBC archivoEvaluacionBC = new ArchivoEvaluacionBC();

        public ArchivoEvaluacionModel() { }

        public List<ArchivoEvaluacionBE> listarArchivosEvaluacion()
        {
            return archivoEvaluacionBC.listarArchivosEvaluacionBE();
        }

        public int insertarArchivoEvaluacion(ArchivoEvaluacionBE archivoEvaluacionBE)
        {
            return archivoEvaluacionBC.insertarArchivoEvaluacion(archivoEvaluacionBE);
        }

        public bool eliminarArchivoEvaluacion(int idArchivo)
        {
            return archivoEvaluacionBC.eliminarArchivoEvaluacion(idArchivo);
        }

        public bool actualizarArchivoEvaluacion(ArchivoEvaluacionBE archivoEvaluacionBE)
        {
            return archivoEvaluacionBC.actualizarArchivoEvaluacion(archivoEvaluacionBE);
        }

    }
}
