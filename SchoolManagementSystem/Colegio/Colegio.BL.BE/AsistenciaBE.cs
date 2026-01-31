using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Colegio.BL.BE
{
    public class AsistenciaBE
    {
        public int asistenciaID { get; set; }
        public CursoBE Curso { get; set; }
        public EstudianteBE Estudiante { get; set; }
        public DateTime Fecha { get; set; }
        public EstadoAsistencia Estado { get; set; }
        public DateTime FechaRegistro { get; set; }
    }

    public enum EstadoAsistencia
    {
        Presente,
        Ausente,
        Tardanza
    }
}
