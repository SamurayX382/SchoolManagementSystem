using Colegio.BL.BC;
using Colegio.BL.BE;

namespace Colegio.PL.WebApp.Models
{
    public class AdministradorModel
    {
        public AdministradorBC administradorBC = new AdministradorBC();
        public AdministradorModel() { }

        public List<AdministradorBE> listarAdministradores()
        {
            return administradorBC.listarAdministradores();
        }

        public int insertarAdministrador(AdministradorBE administradorBE)
        {
            return administradorBC.insertarAdministrador(administradorBE);
        }

        public bool eliminarAdministrador(int administradorID)
        {
            return administradorBC.eliminarAdministrador(administradorID);
        }

        public bool actualizarAdministrador(AdministradorBE administradorBE)
        {
            return administradorBC.actualizarAdministrador(administradorBE);
        }
    }
}
