using Colegio.BL.BE;
using Colegio.DL.DALC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Colegio.BL.BC
{
    public class AdministradorBC
    {
        public AdministradorDALC administradorDALC = new AdministradorDALC();
        
        public List<AdministradorBE> listarAdministradores()
        {
            return administradorDALC.listarAdministradores();
        }

        public int insertarAdministrador(AdministradorBE administradorBE)
        {
            return administradorDALC.insertarAdministrador(administradorBE);
        }

        public bool eliminarAdministrador(int administradorID)
        {
            return administradorDALC.eliminarAdministrador(administradorID);
        }

        public bool actualizarAdministrador(AdministradorBE administradorBE)
        {
            return administradorDALC.actualizarAdministrador(administradorBE);
        }
        
    }
}
