using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Colegio.BL.BE
{
    public class ArchivoEvaluacionBE
    {
        public int IdArchivo { get; set; }
        public EvaluacionBE evaluacionBE { get; set; }
        public string NombreOriginal { get; set; }
        public string RutaArchivo { get; set; }
        public string TipoArchivo { get; set; }
        public DateTime FechaSubida { get; set; }
    }
}
