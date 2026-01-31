using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Colegio.BL.BE
{
    public class EstudianteBE
    {
        public int estudianteID {  get; set; }
        public string? matricula { get; set; }
        public string? grado { get; set; }
        public UsuarioBE? usuariosBE { get; set; }
    }
}
