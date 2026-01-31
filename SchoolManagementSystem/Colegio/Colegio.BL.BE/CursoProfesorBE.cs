using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Colegio.BL.BE
{
    public class CursoProfesorBE
    {
        public int IdCurso { get; set; }
        public int IdProfesor { get; set; }
        public DateTime FechaAsignacion { get; set; }

        // Propiedades auxiliares para mostrar en la vista
        public string? NombreCurso { get; set; }
        public string? NombreCompletoProfesor { get; set; }
    }
}
