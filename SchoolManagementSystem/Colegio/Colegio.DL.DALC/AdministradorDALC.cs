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
    public class AdministradorDALC
    {
        // LISTAR ADMINISTRADORES
        public List<AdministradorBE> listarAdministradores()
        {
            List<AdministradorBE> listaAdministradores = new List<AdministradorBE>();

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            {
                using (SqlCommand cmd = new SqlCommand("USP_Listar_Administradores", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            AdministradorBE administradorBE = new AdministradorBE
                            {
                                administradorID = dr.GetInt32(0),
                                descripcion = dr.GetString(1),
                                usuarioBE = new UsuarioBE
                                {
                                    nombres = dr.GetString(2),
                                    apellidos = dr.GetString(3),
                                    email = dr.GetString(4),
                                    estado = dr.GetString(5).ToLower() == "activo"
                                                ? EstadoUsuario.Activo
                                                : EstadoUsuario.Inactivo,
                                    fechaCreacion = dr.GetDateTime(6),
                                    usuarioID = dr.GetInt32(7)

                                }
                            };

                            listaAdministradores.Add(administradorBE);
                        }
                    }
                }
            }

            return listaAdministradores;
        }

        public AdministradorBE? obtenerAdministradorPorID(int administradorID)
        {
            AdministradorBE? administradorBE = null;

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            using (SqlCommand cmd = new SqlCommand("USP_Obtener_AdministradorPorID", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdAdministrador", administradorID);
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        administradorBE = new AdministradorBE
                        {
                            administradorID = dr.GetInt32(0),
                            usuarioBE = new UsuarioBE
                            {
                                nombres = dr.GetString(1),
                                apellidos = dr.GetString(2),
                                email = dr.GetString(3),
                                estado = Enum.Parse<EstadoUsuario>(dr.GetString(4), true),
                                fechaCreacion = dr.GetDateTime(5),
                                usuarioID = dr.GetInt32(6)
                            },
                            descripcion = dr.IsDBNull(7) ? "" : dr.GetString(7)
                        };
                    }
                }
            }

            return administradorBE;
        }


        // INSERTAR ADMINISTRADOR
        public int insertarAdministrador(AdministradorBE administradorBE)
        {
            int nuevoID = 0;

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            {
                using (SqlCommand cmd = new SqlCommand("USP_Insertar_Administrador", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Datos comunes de Usuario
                    cmd.Parameters.AddWithValue("@Nombre", administradorBE.usuarioBE.nombres);
                    cmd.Parameters.AddWithValue("@Apellido", administradorBE.usuarioBE.apellidos);
                    cmd.Parameters.AddWithValue("@Email", administradorBE.usuarioBE.email);
                    cmd.Parameters.AddWithValue("@PasswordHash", HashPassword(administradorBE.usuarioBE.password));
                    cmd.Parameters.AddWithValue("@Rol", administradorBE.usuarioBE.rol.ToString().ToLower());
                    cmd.Parameters.AddWithValue("@Estado", administradorBE.usuarioBE.estado.ToString().ToLower());

                    // Datos específicos de Administrador
                    cmd.Parameters.AddWithValue("@Descripcion", administradorBE.descripcion);

                    con.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                        nuevoID = Convert.ToInt32(result);
                }
            }

            return nuevoID;
        }

        // ELIMINAR ADMINISTRADOR
        public bool eliminarAdministrador(int administradorID)
        {
            int filasAfectadas = 0;

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            {
                using (SqlCommand cmd = new SqlCommand("USP_Eliminar_Administrador", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@AdministradorID", administradorID);

                    con.Open();
                    filasAfectadas = cmd.ExecuteNonQuery();
                }
            }

            return filasAfectadas > 0;
        }

        // ACTUALIZAR ADMINISTRADOR
        public bool actualizarAdministrador(AdministradorBE administradorBE)
        {
            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            {
                using (SqlCommand cmd = new SqlCommand("USP_Actualizar_Administrador", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Datos comunes de Usuario
                    cmd.Parameters.AddWithValue("@UsuarioID", administradorBE.usuarioBE.usuarioID);
                    cmd.Parameters.AddWithValue("@Nombre", administradorBE.usuarioBE.nombres);
                    cmd.Parameters.AddWithValue("@Apellido", administradorBE.usuarioBE.apellidos);
                    cmd.Parameters.AddWithValue("@Email", administradorBE.usuarioBE.email);
                    cmd.Parameters.AddWithValue("@Estado", administradorBE.usuarioBE.estado.ToString().ToLower());

                    // Datos específicos de Administrador
                    cmd.Parameters.AddWithValue("@AdministradorID", administradorBE.administradorID);
                    cmd.Parameters.AddWithValue("@Descripcion", administradorBE.descripcion);

                    con.Open();
                    object result = cmd.ExecuteScalar();

                    return result != null && Convert.ToInt32(result) == 1;
                }
            }

        }

        // Hashing simple con SHA256
        private string HashPassword(string password)
        {
            using (var sha = System.Security.Cryptography.SHA256.Create())
            {
                var bytes = System.Text.Encoding.UTF8.GetBytes(password);
                var hash = sha.ComputeHash(bytes);
                return BitConverter.ToString(hash).Replace("-", "").ToLower();
            }
        }

    }
}
