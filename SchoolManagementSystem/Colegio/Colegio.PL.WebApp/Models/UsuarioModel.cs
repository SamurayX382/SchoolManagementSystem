using Colegio.BL.BC;
using Colegio.BL.BE;

namespace Colegio.PL.WebApp.Models
{
    public class UsuarioModel
    {
        UsuarioBC usuarioBC = new UsuarioBC();
        public UsuarioModel() { }

        public List<UsuarioBE> listarUsuarios()
        {
            return usuarioBC.listarUsuarios();
        }

        public UsuarioBE LoginUsuario(string email, string password)
        {
            return usuarioBC.LoginUsuario(email, password);
        }

        public bool eliminarUsuario(int usuarioID)
        {
            return usuarioBC.eliminarUsuario(usuarioID);
        }

        public bool actualizarUsuario(UsuarioBE usuarioBE)
        {
            return usuarioBC.actualizarUsuario(usuarioBE);
        }
    }
}
