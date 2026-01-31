using Colegio.BL.BC;
using Colegio.BL.BE;

namespace Colegio.PL.WebApp.Models
{
    public class EvaluacionModel
    {
        public EvaluacionBC evaluacionBC = new EvaluacionBC();
        public EvaluacionModel() { }

        public List<EvaluacionBE> listarEvaluaciones()
        {
            return evaluacionBC.listarEvaluaciones();
        }

        public int insertarEvaluacion(EvaluacionBE evaluacionBE)
        {
            return evaluacionBC.insertarEvaluacion(evaluacionBE);
        }

        public bool eliminarEvaluacion(int evaluacionID)
        {
            return evaluacionBC.eliminarEvaluacion(evaluacionID);
        }

        public bool actualizarEvaluacion(EvaluacionBE evaluacionBE)
        {
            return evaluacionBC.actualizarEvaluacion(evaluacionBE);
        }

    }
}
