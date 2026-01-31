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
    public class CursoDALC
    {
        // LISTAR CURSOS
        public List<CursoBE> listarCursos()
        {
            List<CursoBE> listaCursos = new List<CursoBE>();

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            {
                using (SqlCommand cmd = new SqlCommand("USP_Listar_Cursos", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            CursoBE cursoBE = new CursoBE
                            {
                                cursoID = dr.GetInt32(0),
                                nombre = dr.GetString(1),
                                descripcion = dr.GetString(2),
                                area = dr.GetString(3)
                            };

                            listaCursos.Add(cursoBE);
                        }
                    }
                }
            }

            return listaCursos;
        }

        // OBTENER CURSO POR ID
        public CursoBE? obtenerCursoPorID(int idCurso)
        {
            CursoBE? curso = null;

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            using (SqlCommand cmd = new SqlCommand("USP_Obtener_CursoPorID", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdCurso", idCurso);
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        curso = new CursoBE
                        {
                            cursoID = dr.GetInt32(0),
                            nombre = dr.IsDBNull(1) ? "" : dr.GetString(1),
                            descripcion = dr.IsDBNull(2) ? "" : dr.GetString(2),
                            area = dr.IsDBNull(3) ? "" : dr.GetString(3)
                        };
                    }
                }
            }

            return curso;
        }


        // INSERTAR CURSO
        public int insertarCurso(CursoBE cursoBE)
        {
            int nuevoID = 0;

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            {
                using (SqlCommand cmd = new SqlCommand("USP_Insertar_Curso", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Nombre", cursoBE.nombre);
                    cmd.Parameters.AddWithValue("@Descripcion", cursoBE.descripcion);
                    cmd.Parameters.AddWithValue("@Area", cursoBE.area);

                    con.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                        nuevoID = Convert.ToInt32(result);
                }
            }

            return nuevoID;
        }

        // ELIMINAR CURSO
        public bool eliminarCurso(int cursoID)
        {
            int filasAfectadas = 0;

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            {
                using (SqlCommand cmd = new SqlCommand("USP_Eliminar_Curso", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CursoID", cursoID);

                    con.Open();
                    filasAfectadas = cmd.ExecuteNonQuery();
                }
            }

            return filasAfectadas > 0;
        }

        // ACTUALIZAR CURSO
        public bool actualizarCurso(CursoBE cursoBE)
        {
            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            {
                using (SqlCommand cmd = new SqlCommand("USP_Actualizar_Curso", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@CursoID", cursoBE.cursoID);
                    cmd.Parameters.AddWithValue("@Nombre", cursoBE.nombre);
                    cmd.Parameters.AddWithValue("@Descripcion", cursoBE.descripcion);
                    cmd.Parameters.AddWithValue("@Area", cursoBE.area);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            // Si no hubo excepción, consideramos éxito
            return true;

        }
        // LISTAR CURSOS POR ESTUDIANTE
        public List<CursoBE> ListarCursosPorEstudiante(int estudianteID)
        {
            List<CursoBE> listaCursos = new List<CursoBE>();

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            using (SqlCommand cmd = new SqlCommand("USP_Listar_CursosPorEstudiante", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                // CORRECCIÓN: nombre del parámetro exacto
                cmd.Parameters.AddWithValue("@IdEstudiante", estudianteID);

                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        CursoBE cursoBE = new CursoBE
                        {
                            cursoID = dr.GetInt32(0),
                            nombre = dr.IsDBNull(1) ? "" : dr.GetString(1),
                            descripcion = dr.IsDBNull(2) ? "" : dr.GetString(2),
                            area = dr.IsDBNull(3) ? "" : dr.GetString(3)
                        };
                        listaCursos.Add(cursoBE);
                    }
                }
            }

            return listaCursos;
        }

        public List<CursoBE> ListarCursosPorProfesor(int profesorID)
        {
            List<CursoBE> listaCursos = new List<CursoBE>();

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            using (SqlCommand cmd = new SqlCommand("USP_Listar_CursosPorProfesor", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                // Revisar el parámetro exacto de tu SP
                cmd.Parameters.AddWithValue("@IdProfesor", profesorID);

                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        CursoBE cursoBE = new CursoBE
                        {
                            cursoID = dr.GetInt32(0),
                            nombre = dr.IsDBNull(1) ? "" : dr.GetString(1),
                            descripcion = dr.IsDBNull(2) ? "" : dr.GetString(2),
                            area = dr.IsDBNull(3) ? "" : dr.GetString(3)
                        };
                        listaCursos.Add(cursoBE);
                    }
                }
            }

            return listaCursos;
        }

        public List<HorarioClaseBE> listarHorariosPorCurso(int idCurso)
        {
            var lista = new List<HorarioClaseBE>();

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            using (var cmd = new SqlCommand("USP_ListarHorariosPorCurso", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_curso", idCurso);

                con.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var horario = new HorarioClaseBE
                        {
                            horarioID = reader.GetInt32(reader.GetOrdinal("id_horario")),
                            cursoID = idCurso,
                            aulaID = reader.GetInt32(reader.GetOrdinal("id_aula")),
                            nombreAula = reader.GetString(reader.GetOrdinal("nombre_aula")),
                            diasSemana = reader.GetString(reader.GetOrdinal("dia_semana"))
                                           .Split(',')
                                           .Select(d => d.Trim())
                                           .ToList(),
                            HoraInicio = reader.GetTimeSpan(reader.GetOrdinal("hora_inicio")),
                            HoraFin = reader.GetTimeSpan(reader.GetOrdinal("hora_fin"))
                        };
                        lista.Add(horario);
                    }
                }
            }

            return lista;
        }




    }
}
