using Colegio.BL.BE;
using Colegio.DL.DALC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Colegio.BL.BC
{
    public class EvaluacionBC
    {
        public EvaluacionDALC evaluacionDALC = new EvaluacionDALC();

        
        public List<EvaluacionBE> listarEvaluaciones()
        {
            return evaluacionDALC.listarEvaluaciones();
        }

        public int insertarEvaluacion(EvaluacionBE evaluacionBE)
        {
            return evaluacionDALC.insertarEvaluacion(evaluacionBE);
        }

        public bool eliminarEvaluacion(int evaluacionID)
        {
            return evaluacionDALC.eliminarEvaluacion(evaluacionID);
        }

        public bool actualizarEvaluacion(EvaluacionBE evaluacionBE)
        {
            return evaluacionDALC.actualizarEvaluacion(evaluacionBE);
        }
        
    }
}
