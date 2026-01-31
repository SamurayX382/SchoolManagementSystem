using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Colegio.BL.BE
{
    public class EvaluacionBE
    {
        public int? evaluacionID { get; set; }
        public CursoBE cursoBE { get; set; }
        public string? titulo { get; set; }
        public string? descripcion { get; set; }
        public TipoEvaluacion tipo {  get; set; }
        public DateTime fecha { get; set; }
        public decimal puntajeMaximo { get; set; }
        public decimal porcentaje { get; set; }
    }

    public enum TipoEvaluacion
    {
        Examen,
        Tarea,
        Proyecto,
        Quiz
    }
}
