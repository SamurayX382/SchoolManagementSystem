using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Colegio.BL.BE
{
    public class ProfesorBE
    {
        public int profesorID {  get; set; }
        public string especialidad { get; set; }
        public UsuarioBE usuariosBE { get; set; }
    }
}
