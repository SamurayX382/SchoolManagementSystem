using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Colegio.BL.BE
{
    public class HorarioClaseBE
    {
        public int horarioID { get; set; }
        public int cursoID { get; set; }

        [NotMapped]
        public string nombreCurso { get; set; }

        public int aulaID { get; set; }

        [NotMapped]
        public string nombreAula { get; set; }

        public List<string> diasSemana { get; set; } // para múltiples días
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }

    }
    public enum DiaSemana
    {
        Lunes,
        Martes,
        Miércoles,
        Jueves,
        Viernes
    }
}
