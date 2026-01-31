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
    public class EstudianteDALC
    {

        public List<EstudianteBE> listarEstudiantes()
        {
            List<EstudianteBE> listaEstudiantes = new List<EstudianteBE>();

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            {
                using (SqlCommand cmd = new SqlCommand("USP_Listar_Estudiantes", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            var estudianteBE = new EstudianteBE
                            {
                                estudianteID = dr.GetInt32(0),
                                matricula = dr.IsDBNull(1) ? null : dr.GetString(1),
                                grado = dr.IsDBNull(2) ? "" : dr.GetString(2),
                                usuariosBE = new UsuarioBE
                                {
                                    nombres = dr.IsDBNull(3) ? "" : dr.GetString(3),
                                    apellidos = dr.IsDBNull(4) ? "" : dr.GetString(4),
                                    email = dr.IsDBNull(5) ? "" : dr.GetString(5),
                                    estado = dr.IsDBNull(6) ? EstadoUsuario.Inactivo :
                                             dr.GetString(6).Trim().ToLower() == "activo"
                                             ? EstadoUsuario.Activo
                                             : EstadoUsuario.Inactivo,
                                    fechaCreacion = dr.IsDBNull(7) ? DateTime.MinValue : dr.GetDateTime(7),
                                    usuarioID = dr.IsDBNull(8) ? 0 : dr.GetInt32(8)
                                }
                            };

                            listaEstudiantes.Add(estudianteBE);
                        }
                    }
                }
            }

            return listaEstudiantes;
        }

        public EstudianteBE? obtenerEstudiantePorID(int idEstudiante)
        {
            EstudianteBE? estudiante = null;

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            using (SqlCommand cmd = new SqlCommand("USP_Obtener_EstudiantePorID", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdEstudiante", idEstudiante);
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        estudiante = new EstudianteBE
                        {
                            estudianteID = dr.GetInt32(dr.GetOrdinal("id_estudiante")),
                            matricula = dr.IsDBNull(dr.GetOrdinal("matricula")) ? null : dr.GetString(dr.GetOrdinal("matricula")),
                            grado = dr.IsDBNull(dr.GetOrdinal("grado")) ? "" : dr.GetString(dr.GetOrdinal("grado")),
                            usuariosBE = new UsuarioBE
                            {
                                nombres = dr.IsDBNull(dr.GetOrdinal("nombre")) ? "" : dr.GetString(dr.GetOrdinal("nombre")),   // 👈 ahora usa "nombre"
                                apellidos = dr.IsDBNull(dr.GetOrdinal("apellido")) ? "" : dr.GetString(dr.GetOrdinal("apellido")), // 👈 ahora usa "apellido"
                                email = dr.IsDBNull(dr.GetOrdinal("email")) ? "" : dr.GetString(dr.GetOrdinal("email")),
                                estado = dr.IsDBNull(dr.GetOrdinal("estado")) ? EstadoUsuario.Inactivo :
                                         dr.GetString(dr.GetOrdinal("estado")).Trim().ToLower() == "activo"
                                         ? EstadoUsuario.Activo
                                         : EstadoUsuario.Inactivo,
                                fechaCreacion = dr.IsDBNull(dr.GetOrdinal("fecha_creacion")) ? DateTime.MinValue : dr.GetDateTime(dr.GetOrdinal("fecha_creacion")), // 👈 ahora usa "fecha_creacion"
                                usuarioID = dr.IsDBNull(dr.GetOrdinal("id_usuario")) ? 0 : dr.GetInt32(dr.GetOrdinal("id_usuario")) // 👈 ahora usa "id_usuario"
                            }
                        };
                    }
                }
            }

            return estudiante;
        }




        public int insertarEstudiante(EstudianteBE estudianteBE)
        {
            int nuevoID = 0;

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            {
                using (SqlCommand cmd = new SqlCommand("USP_Insertar_Estudiante", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Datos comunes de Usuario
                    cmd.Parameters.AddWithValue("@Nombre", estudianteBE.usuariosBE.nombres);
                    cmd.Parameters.AddWithValue("@Apellido", estudianteBE.usuariosBE.apellidos);
                    cmd.Parameters.AddWithValue("@Email", estudianteBE.usuariosBE.email);
                    cmd.Parameters.AddWithValue("@PasswordHash", HashPassword(estudianteBE.usuariosBE.password));
                    cmd.Parameters.AddWithValue("@Rol", estudianteBE.usuariosBE.rol.ToString().ToLower());
                    cmd.Parameters.AddWithValue("@Estado", estudianteBE.usuariosBE.estado.ToString().ToLower());

                    // Datos específicos de Estudiante
                    cmd.Parameters.AddWithValue("@Matricula", estudianteBE.matricula);
                    cmd.Parameters.AddWithValue("@Grado", estudianteBE.grado);

                    con.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                        nuevoID = Convert.ToInt32(result);
                }
            }

            return nuevoID;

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

        public bool eliminarEstudiante(int estudianteID)
        {
            int filasAfectadas = 0;

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            {
                using (SqlCommand cmd = new SqlCommand("USP_Eliminar_Estudiante", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@EstudianteID", estudianteID);

                    con.Open();
                    filasAfectadas = cmd.ExecuteNonQuery();
                }
            }

            return filasAfectadas > 0;
        }

        public bool actualizarEstudiante(EstudianteBE estudianteBE)
        {
            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            {
                using (SqlCommand cmd = new SqlCommand("USP_Actualizar_Estudiante", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Datos comunes de Usuario
                    cmd.Parameters.AddWithValue("@UsuarioID", estudianteBE.usuariosBE.usuarioID);
                    cmd.Parameters.AddWithValue("@Nombre", estudianteBE.usuariosBE.nombres);
                    cmd.Parameters.AddWithValue("@Apellido", estudianteBE.usuariosBE.apellidos);
                    cmd.Parameters.AddWithValue("@Email", estudianteBE.usuariosBE.email);
                    cmd.Parameters.AddWithValue("@Estado", estudianteBE.usuariosBE.estado.ToString().ToLower());

                    // Datos específicos de Estudiante
                    cmd.Parameters.AddWithValue("@EstudianteID", estudianteBE.estudianteID);
                    cmd.Parameters.AddWithValue("@Matricula", estudianteBE.matricula ?? string.Empty);
                    cmd.Parameters.AddWithValue("@Grado", estudianteBE.grado);

                    con.Open();
                    object result = cmd.ExecuteScalar();

                    return result != null && Convert.ToInt32(result) == 1;
                }
            }
        }

        public List<EstudianteBE> listarEstudiantesPorCurso(int idCurso)
        {
            var lista = new List<EstudianteBE>();

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            using (SqlCommand cmd = new SqlCommand("USP_Listar_EstudiantesPorCurso", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdCurso", idCurso);

                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new EstudianteBE
                        {
                            estudianteID = dr.GetInt32(0),
                            matricula = dr.IsDBNull(1) ? null : dr.GetString(1),
                            grado = dr.GetString(2),
                            usuariosBE = new UsuarioBE
                            {
                                usuarioID = dr.GetInt32(3),
                                nombres = dr.GetString(4),   // ahora singular
                                apellidos = dr.GetString(5), // ahora singular
                                email = dr.GetString(6)
                            }
                        });
                    }
                }
            }

            return lista;
        }
    }
}
