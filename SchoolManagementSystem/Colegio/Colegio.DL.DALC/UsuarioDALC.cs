using Colegio.BL.BE;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Colegio.DL.DALC
{
    public class UsuarioDALC
    {
        public List<UsuarioBE> listarUsuarios()
        {
            List<UsuarioBE> listaUsuarios = new List<UsuarioBE>();

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            {
                using (SqlCommand cmd = new SqlCommand("USP_Listar_Usuarios", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            UsuarioBE usuarioBE = new UsuarioBE
                            {
                                usuarioID = dr.GetInt32(0),
                                nombres = dr.GetString(1),
                                apellidos = dr.GetString(2),
                                email = dr.GetString(3),
                                estado = (EstadoUsuario)Enum.Parse(typeof(EstadoUsuario),
                                dr.GetString(4), true)
                            };

                            listaUsuarios.Add(usuarioBE);
                        }
                    }
                }
            }
            return listaUsuarios;
        }

        public UsuarioBE? obtenerUsuarioPorID(int usuarioID)
        {
            UsuarioBE? usuarioBE = null;

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            using (SqlCommand cmd = new SqlCommand("USP_Obtener_UsuarioPorID", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdUsuario", usuarioID);
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        usuarioBE = new UsuarioBE
                        {
                            usuarioID = dr.GetInt32(0),
                            nombres = dr.GetString(1),
                            apellidos = dr.GetString(2),
                            email = dr.GetString(3),
                            rol = Enum.Parse<Rol>(dr.GetString(4), true),
                            estado = Enum.Parse<EstadoUsuario>(dr.GetString(5), true),
                            fechaCreacion = dr.GetDateTime(6)
                        };
                    }
                }
            }

            return usuarioBE;
        }

        public UsuarioBE LoginUsuario(string email, string password)
        {
            UsuarioBE usuarioBE = null;

            // Convertir la contraseña a hash antes de enviarla
            string passwordHash = HashPassword(password);

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            {
                using (SqlCommand cmd = new SqlCommand("USP_Usuario_Login", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);

                    con.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            usuarioBE = new UsuarioBE
                            {
                                usuarioID = dr.GetInt32(dr.GetOrdinal("id_usuario")),
                                nombres = dr.GetString(dr.GetOrdinal("nombre")),
                                apellidos = dr.GetString(dr.GetOrdinal("apellido")),
                                email = dr.GetString(dr.GetOrdinal("email")),
                                rol = Enum.Parse<Rol>(dr.GetString(dr.GetOrdinal("rol")), true),
                                estado = Enum.Parse<EstadoUsuario>(dr.GetString(dr.GetOrdinal("estado")), true),
                                fechaCreacion = dr.GetDateTime(dr.GetOrdinal("fecha_creacion"))
                            };
                        }
                    }
                }
            }

            return usuarioBE;
        }

        // Ejemplo simple de hashing con SHA256
        private string HashPassword(string password)
        {
            using (var sha = System.Security.Cryptography.SHA256.Create())
            {
                var bytes = System.Text.Encoding.UTF8.GetBytes(password);
                var hash = sha.ComputeHash(bytes);
                return BitConverter.ToString(hash).Replace("-", "").ToLower();
            }
        }

        public bool eliminarUsuario(int usuarioID)
        {
            int filasAfectadas = 0;

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            {
                using (SqlCommand cmd = new SqlCommand("USP_Eliminar_Usuario", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UsuarioID", usuarioID);

                    con.Open();
                    filasAfectadas = cmd.ExecuteNonQuery();
                }
            }

            return filasAfectadas > 0;
        }

        public bool actualizarUsuario(UsuarioBE usuarioBE)
        {
            int filasAfectadas = 0;

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            {
                using (SqlCommand cmd = new SqlCommand("USP_Actualizar_Usuario", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UsuarioID", usuarioBE.usuarioID);
                    cmd.Parameters.AddWithValue("@Nombre", usuarioBE.nombres);
                    cmd.Parameters.AddWithValue("@Apellido", usuarioBE.apellidos);
                    cmd.Parameters.AddWithValue("@Email", usuarioBE.email);

                    con.Open();
                    filasAfectadas = cmd.ExecuteNonQuery();
                }
            }
            return filasAfectadas > 0;
        }


    }
}
