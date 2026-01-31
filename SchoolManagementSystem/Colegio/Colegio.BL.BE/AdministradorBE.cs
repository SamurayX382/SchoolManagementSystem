using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Colegio.BL.BE
{
    public class AdministradorBE
    {
        public int administradorID { get; set; }
        public string descripcion { get; set; }
        public UsuarioBE usuarioBE { get; set; }
    }
}
