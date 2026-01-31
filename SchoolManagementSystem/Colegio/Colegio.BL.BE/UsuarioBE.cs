    using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Colegio.BL.BE
{
    public class UsuarioBE
    {
        public int usuarioID { get; set; }
        public string? nombres { get; set; }
        public string? apellidos { get; set; }
        public string? email { get; set; }
        public string? password { get; set; }
        
        public Rol rol { get; set; }
        public EstadoUsuario estado { get; set; }

        public DateTime fechaCreacion { get; set; }
    }

    public enum Rol
    {
        Administrador,
        Profesor,
        Estudiante
    }

    public enum EstadoUsuario
    {
        Activo,
        Inactivo
    }
}
