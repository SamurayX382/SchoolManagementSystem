using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Colegio.BL.BE
{
    public class CursoEstudianteBE
    {
        public int IdCurso { get; set; }
        public int IdEstudiante { get; set; }
        
        // Propiedades auxiliares para mostrar en la vista
        public string? NombreCurso { get; set; }
        public string? NombreCompletoEstudiante { get; set; }

    }
}
