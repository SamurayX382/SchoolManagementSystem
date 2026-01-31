using Colegio.BL.BE;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Colegio.DL.DALC
{
    public class AsistenciaDALC
    {
        public List<AsistenciaBE> listarAsistencias()
        {
            List<AsistenciaBE> lista = new List<AsistenciaBE>();

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            {
                using (SqlCommand cmd = new SqlCommand("USP_Listar_Asistencias", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            AsistenciaBE asistenciaBE = new AsistenciaBE
                            {
                                asistenciaID = dr.GetInt32(0),
                                Curso = new CursoBE { cursoID = dr.GetInt32(1) },
                                Estudiante = new EstudianteBE { estudianteID = dr.GetInt32(2) },
                                Fecha = dr.GetDateTime(3),
                                Estado = Enum.Parse<EstadoAsistencia>(dr.GetString(4), true),
                                FechaRegistro = dr.GetDateTime(5)
                            };

                            lista.Add(asistenciaBE);
                        }
                    }
                }
            }

            return lista;
        }

        public int insertarAsistencia(AsistenciaBE asistenciaBE)
        {
            int nuevoID = 0;

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            {
                using (SqlCommand cmd = new SqlCommand("USP_Insertar_Asistencia", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@IdCurso", asistenciaBE.Curso.cursoID);
                    cmd.Parameters.AddWithValue("@IdEstudiante", asistenciaBE.Estudiante.estudianteID);
                    cmd.Parameters.AddWithValue("@Fecha", asistenciaBE.Fecha);
                    cmd.Parameters.AddWithValue("@Estado", asistenciaBE.Estado.ToString());
                    cmd.Parameters.AddWithValue("@FechaRegistro", asistenciaBE.FechaRegistro);

                    con.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                        nuevoID = Convert.ToInt32(result);
                }
            }

            return nuevoID;
        }

        public bool actualizarAsistencia(AsistenciaBE asistenciaBE)
        {
            int filasAfectadas = 0;

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            {
                using (SqlCommand cmd = new SqlCommand("USP_Actualizar_Asistencia", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@AsistenciaID", asistenciaBE.asistenciaID);
                    cmd.Parameters.AddWithValue("@IdCurso", asistenciaBE.Curso.cursoID);
                    cmd.Parameters.AddWithValue("@IdEstudiante", asistenciaBE.Estudiante.estudianteID);
                    cmd.Parameters.AddWithValue("@Fecha", asistenciaBE.Fecha);
                    cmd.Parameters.AddWithValue("@Estado", asistenciaBE.Estado.ToString());
                    cmd.Parameters.AddWithValue("@FechaRegistro", asistenciaBE.FechaRegistro);

                    con.Open();
                    filasAfectadas = cmd.ExecuteNonQuery();
                }
            }

            return filasAfectadas > 0;
        }

        public bool eliminarAsistencia(int asistenciaID)
        {
            int filasAfectadas = 0;

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            {
                using (SqlCommand cmd = new SqlCommand("USP_Eliminar_Asistencia", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@AsistenciaID", asistenciaID);

                    con.Open();
                    filasAfectadas = cmd.ExecuteNonQuery();
                }
            }

            return filasAfectadas > 0;
        }
    }
}
