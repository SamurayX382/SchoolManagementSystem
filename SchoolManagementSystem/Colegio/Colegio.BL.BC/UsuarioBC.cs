using Colegio.BL.BE;
using Colegio.DL.DALC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Colegio.BL.BC
{
    public class UsuarioBC
    {
        public UsuarioDALC usuarioDALC = new UsuarioDALC();

        public List<UsuarioBE> listarUsuarios()
        {
            return usuarioDALC.listarUsuarios();
        }

        public UsuarioBE LoginUsuario(string email, string password)
        {
            return usuarioDALC.LoginUsuario(email, password);
        }

        public bool eliminarUsuario(int usuarioID)
        {
            return usuarioDALC.eliminarUsuario(usuarioID);
        }

        public bool actualizarUsuario(UsuarioBE usuarioBE)
        {
            return usuarioDALC.actualizarUsuario(usuarioBE);
        }

    }
}
