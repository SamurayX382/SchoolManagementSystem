using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Colegio.BL.BE;

namespace Colegio.DL.DALC
{
    public class NotaDALC
    {
        public List<NotaBE> listarNotas()
        {
            var lista = new List<NotaBE>();

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            using (SqlCommand cmd = new SqlCommand("USP_Listar_Notas", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new NotaBE
                        {
                            notaID = dr.GetInt32(0),
                            puntajeObtenido = dr.GetDecimal(1),
                            fechaRegistro = dr.GetDateTime(2),
                            evaluacionBE = new EvaluacionBE { evaluacionID = dr.GetInt32(3), titulo = dr.GetString(4) },
                            estudianteBE = new EstudianteBE { estudianteID = dr.GetInt32(5) }
                        });
                    }
                }
            }

            return lista;
        }

        public int insertarNota(NotaBE notaBE)
        {
            int nuevoID = 0;

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            using (SqlCommand cmd = new SqlCommand("USP_Insertar_Nota", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@IdEvaluacion", SqlDbType.Int) { Value = notaBE.evaluacionBE.evaluacionID });
                cmd.Parameters.Add(new SqlParameter("@IdEstudiante", SqlDbType.Int) { Value = notaBE.estudianteBE.estudianteID });
                var pPuntaje = new SqlParameter("@PuntajeObtenido", SqlDbType.Decimal) { Precision = 5, Scale = 2, Value = notaBE.puntajeObtenido };
                cmd.Parameters.Add(pPuntaje);
                cmd.Parameters.Add(new SqlParameter("@FechaRegistro", SqlDbType.Date) { Value = notaBE.fechaRegistro.Date });

                con.Open();
                object result = cmd.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    nuevoID = Convert.ToInt32(result);
                    notaBE.notaID = nuevoID; // ✅ asigna al modelo
                }
            }

            return nuevoID;
        }










        public bool actualizarNota(NotaBE notaBE)
        {
            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            using (SqlCommand cmd = new SqlCommand("USP_Actualizar_Nota", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdNota", notaBE.notaID);
                cmd.Parameters.AddWithValue("@PuntajeObtenido", notaBE.puntajeObtenido);

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool eliminarNota(int idNota)
        {
            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            using (SqlCommand cmd = new SqlCommand("USP_Eliminar_Nota", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdNota", idNota);

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Listar notas de un alumno específico
        public List<NotaBE> listarNotasPorAlumno(int idEstudiante)
        {
            var lista = new List<NotaBE>();

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            using (SqlCommand cmd = new SqlCommand("USP_Listar_NotasPorAlumno", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdEstudiante", idEstudiante);
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new NotaBE
                        {
                            notaID = dr.GetInt32(0),
                            puntajeObtenido = dr.GetDecimal(1),
                            fechaRegistro = dr.GetDateTime(2),
                            evaluacionBE = new EvaluacionBE { evaluacionID = dr.GetInt32(3), titulo = dr.GetString(4) },
                            estudianteBE = new EstudianteBE { estudianteID = idEstudiante }
                        });
                    }
                }
            }

            return lista;
        }

        // Listar notas de un curso para un profesor
        public List<NotaBE> listarNotasPorCurso(int idCurso, int idProfesor)
        {
            var lista = new List<NotaBE>();

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            using (SqlCommand cmd = new SqlCommand("USP_Listar_NotasPorCurso", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdCurso", idCurso);
                cmd.Parameters.AddWithValue("@IdProfesor", idProfesor);
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new NotaBE
                        {
                            notaID = dr.GetInt32(0),
                            puntajeObtenido = dr.GetDecimal(1),
                            fechaRegistro = dr.GetDateTime(2),
                            evaluacionBE = new EvaluacionBE
                            {
                                evaluacionID = dr.GetInt32(3),
                                titulo = dr.GetString(4),
                                cursoBE = new CursoBE
                                {
                                    cursoID = dr.GetInt32(5),
                                    nombre = dr.GetString(6)
                                }
                            },
                            estudianteBE = new EstudianteBE
                            {
                                estudianteID = dr.GetInt32(7),
                                usuariosBE = new UsuarioBE
                                {
                                    nombres = dr.GetString(8),
                                    apellidos = dr.GetString(9)
                                }
                            }
                        });
                    }
                }
            }

            return lista;
        }
        public List<NotaBE>? ListarNotasPorEstudiante(int profesorID)
        {
            throw new NotImplementedException();
        }

        public List<NotaBE> listarNotasPorIdYCurso(int idCurso, int idEstudiante)
        {
            var notas = new List<NotaBE>();

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            using (var cmd = new SqlCommand("sp_listarNotasPorIdYCurso", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_curso", idCurso);
                cmd.Parameters.AddWithValue("@id_estudiante", idEstudiante);

                con.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        notas.Add(new NotaBE
                        {
                            notaID = reader.GetInt32(reader.GetOrdinal("id_nota")),
                            puntajeObtenido = reader.GetDecimal(reader.GetOrdinal("puntaje_obtenido")),
                            fechaRegistro = reader.GetDateTime(reader.GetOrdinal("fecha_registro")),
                            estudianteBE = new EstudianteBE
                            {
                                estudianteID = reader.GetInt32(reader.GetOrdinal("id_estudiante")),
                                grado = reader["grado"].ToString(),
                                usuariosBE = new UsuarioBE
                                {
                                    nombres = reader["nombre"].ToString(),
                                    apellidos = reader["apellido"].ToString(),
                                    email = reader["email"].ToString()
                                }
                            },
                            evaluacionBE = new EvaluacionBE
                            {
                                evaluacionID = reader.GetInt32(reader.GetOrdinal("id_evaluacion")),
                                titulo = reader["titulo"].ToString(),
                                tipo = (TipoEvaluacion)Enum.Parse(typeof(TipoEvaluacion), reader["tipo"].ToString(), true),
                                puntajeMaximo = reader.GetDecimal(reader.GetOrdinal("puntaje_maximo")),
                                porcentaje = reader.GetDecimal(reader.GetOrdinal("porcentaje")),
                                fecha = reader.GetDateTime(reader.GetOrdinal("fecha"))
                            }
                        });
                    }
                }
            }

            return notas;
        }

        public List<NotaBE> ObtenerNotasPorEstudianteYCurso(int idCurso, int idEstudiante)
        {
            var notas = new List<NotaBE>();

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            using (var cmd = new SqlCommand("USP_ObtenerNotasPorEstudianteYCurso", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_curso", idCurso);
                cmd.Parameters.AddWithValue("@id_estudiante", idEstudiante);

                con.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var nota = new NotaBE
                        {
                            notaID = reader.GetInt32(reader.GetOrdinal("id_nota")),
                            puntajeObtenido = reader.GetDecimal(reader.GetOrdinal("puntaje_obtenido")),
                            fechaRegistro = reader.GetDateTime(reader.GetOrdinal("fecha_registro")),

                            estudianteBE = new EstudianteBE
                            {
                                estudianteID = reader.GetInt32(reader.GetOrdinal("id_estudiante")),
                                grado = reader.IsDBNull(reader.GetOrdinal("grado")) ? "" : reader.GetString(reader.GetOrdinal("grado")),
                                usuariosBE = new UsuarioBE
                                {
                                    nombres = reader.IsDBNull(reader.GetOrdinal("nombre")) ? "" : reader.GetString(reader.GetOrdinal("nombre")),
                                    apellidos = reader.IsDBNull(reader.GetOrdinal("apellido")) ? "" : reader.GetString(reader.GetOrdinal("apellido")),
                                    email = reader.IsDBNull(reader.GetOrdinal("email")) ? "" : reader.GetString(reader.GetOrdinal("email"))
                                }
                            },

                            evaluacionBE = new EvaluacionBE
                            {
                                evaluacionID = reader.GetInt32(reader.GetOrdinal("id_evaluacion")),
                                titulo = reader.IsDBNull(reader.GetOrdinal("titulo")) ? "" : reader.GetString(reader.GetOrdinal("titulo")),
                                tipo = (TipoEvaluacion)Enum.Parse(typeof(TipoEvaluacion), reader.GetString(reader.GetOrdinal("tipo")), true),
                                puntajeMaximo = reader.GetDecimal(reader.GetOrdinal("puntaje_maximo")),
                                porcentaje = reader.GetDecimal(reader.GetOrdinal("porcentaje")),
                                fecha = reader.GetDateTime(reader.GetOrdinal("fecha"))
                            }
                        };

                        notas.Add(nota);
                    }
                }
            }

            return notas;
        }


    }
}
