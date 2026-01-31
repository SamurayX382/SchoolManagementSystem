using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Colegio.BL.BE
{
    public class NotaBE
    {
        public int? notaID { get; set; }
        public EvaluacionBE evaluacionBE { get; set; }
        public EstudianteBE estudianteBE { get; set; }
        public decimal puntajeObtenido { get; set; }
        public DateTime fechaRegistro { get; set; }
    }
}
