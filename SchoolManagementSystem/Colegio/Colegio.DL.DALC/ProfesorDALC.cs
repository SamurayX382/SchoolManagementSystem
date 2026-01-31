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
    public class ProfesorDALC
    {
        // LISTAR PROFESORES
        public List<ProfesorBE> listarProfesores()
        {
            List<ProfesorBE> listaProfesores = new List<ProfesorBE>();

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            {
                using (SqlCommand cmd = new SqlCommand("USP_Listar_Profesores", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            ProfesorBE profesorBE = new ProfesorBE
                            {
                                profesorID = dr.GetInt32(0),
                                especialidad = dr.GetString(1),
                                usuariosBE = new UsuarioBE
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

                            listaProfesores.Add(profesorBE);
                        }
                    }
                }
            }

            return listaProfesores;
        }

        public ProfesorBE? obtenerProfesorPorID(int profesorID)
        {
            ProfesorBE? profesorBE = null;

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            using (SqlCommand cmd = new SqlCommand("USP_Obtener_ProfesorPorID", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdProfesor", profesorID);
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        profesorBE = new ProfesorBE
                        {
                            profesorID = dr.GetInt32(0),
                            especialidad = dr.GetString(1),
                            usuariosBE = new UsuarioBE
                            {
                                nombres = dr.GetString(2),
                                apellidos = dr.GetString(3),
                                email = dr.GetString(4),
                                estado = Enum.Parse<EstadoUsuario>(dr.GetString(5), true),
                                fechaCreacion = dr.GetDateTime(6),
                                usuarioID = dr.GetInt32(7)
                            }
                        };
                    }
                }
            }

            return profesorBE;
        }


        // INSERTAR PROFESOR
        public int insertarProfesor(ProfesorBE profesorBE)
        {
            int nuevoID = 0;

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            {
                using (SqlCommand cmd = new SqlCommand("USP_Insertar_Profesor", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Datos comunes de Usuario
                    cmd.Parameters.AddWithValue("@Nombre", profesorBE.usuariosBE.nombres);
                    cmd.Parameters.AddWithValue("@Apellido", profesorBE.usuariosBE.apellidos);
                    cmd.Parameters.AddWithValue("@Email", profesorBE.usuariosBE.email);
                    cmd.Parameters.AddWithValue("@PasswordHash", HashPassword(profesorBE.usuariosBE.password));
                    cmd.Parameters.AddWithValue("@Rol", profesorBE.usuariosBE.rol.ToString().ToLower());
                    cmd.Parameters.AddWithValue("@Estado", profesorBE.usuariosBE.estado.ToString().ToLower());

                    // Datos específicos de Profesor
                    cmd.Parameters.AddWithValue("@Especialidad", profesorBE.especialidad);

                    con.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                        nuevoID = Convert.ToInt32(result);
                }
            }

            return nuevoID;
        }

        // ELIMINAR PROFESOR
        public bool eliminarProfesor(int profesorID)
        {
            int filasAfectadas = 0;

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            {
                using (SqlCommand cmd = new SqlCommand("USP_Eliminar_Profesor", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ProfesorID", profesorID);

                    con.Open();
                    filasAfectadas = cmd.ExecuteNonQuery();
                }
            }

            return filasAfectadas > 0;
        }

        // ACTUALIZAR PROFESOR
        public bool actualizarProfesor(ProfesorBE profesorBE)
        {
            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            using (SqlCommand cmd = new SqlCommand("USP_Actualizar_Profesor", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                // Datos comunes de Usuario
                cmd.Parameters.AddWithValue("@UsuarioID", profesorBE.usuariosBE.usuarioID);
                cmd.Parameters.AddWithValue("@Nombre", profesorBE.usuariosBE.nombres);
                cmd.Parameters.AddWithValue("@Apellido", profesorBE.usuariosBE.apellidos);
                cmd.Parameters.AddWithValue("@Email", profesorBE.usuariosBE.email);
                cmd.Parameters.AddWithValue("@Estado", profesorBE.usuariosBE.estado.ToString().ToLower());

                // Datos específicos de Profesor
                cmd.Parameters.AddWithValue("@ProfesorID", profesorBE.profesorID);
                cmd.Parameters.AddWithValue("@Especialidad", profesorBE.especialidad);

                con.Open();
                object result = cmd.ExecuteScalar();
                return result != null && Convert.ToInt32(result) == 1;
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

        public ProfesorBE obtenerProfesorPorCurso(int idCurso)
        {
            ProfesorBE profesor = null;

            using (var con = Conexion.GetConnectionColegioBD())
            using (var cmd = new SqlCommand("sp_obtenerProfesorPorCurso", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_curso", idCurso);

                con.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        profesor = new ProfesorBE
                        {
                            profesorID = reader.GetInt32(reader.GetOrdinal("id_profesor")),
                            especialidad = reader["especialidad"].ToString(),
                            usuariosBE = new UsuarioBE
                            {
                                nombres = reader["nombre"].ToString(),
                                apellidos = reader["apellido"].ToString(),
                                email = reader["email"].ToString()
                            }
                        };
                    }
                }
            }

            return profesor;
        }

    }
}
