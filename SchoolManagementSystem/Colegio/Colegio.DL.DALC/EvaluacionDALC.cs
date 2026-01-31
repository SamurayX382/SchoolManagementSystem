using Colegio.BL.BE;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Colegio.DL.DALC
{
    public class EvaluacionDALC
    {
        public List<EvaluacionBE> listarEvaluaciones()
        {
            List<EvaluacionBE> lista = new List<EvaluacionBE>();

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            {
                using (SqlCommand cmd = new SqlCommand("USP_Listar_Evaluaciones", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            EvaluacionBE evaluacionBE = new EvaluacionBE
                            {
                                evaluacionID = dr.GetInt32(0),
                                cursoBE = new CursoBE
                                {
                                    cursoID = dr.GetInt32(1)
                                },
                                titulo = dr.GetString(2),
                                descripcion = dr.GetString(3),
                                tipo = Enum.Parse<TipoEvaluacion>(dr.GetString(4), true),
                                fecha = dr.GetDateTime(5),
                                puntajeMaximo = dr.GetDecimal(6),
                                porcentaje = dr.GetDecimal(7)
                            };

                            lista.Add(evaluacionBE);
                        }
                    }
                }
            }

            return lista;
        }

        public int insertarEvaluacion(EvaluacionBE evaluacionBE)
        {
            int nuevoID = 0;

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            using (SqlCommand cmd = new SqlCommand("USP_Insertar_Evaluacion", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@IdCurso", evaluacionBE.cursoBE.cursoID);
                cmd.Parameters.AddWithValue("@Titulo", evaluacionBE.titulo);
                cmd.Parameters.AddWithValue("@Descripcion", evaluacionBE.descripcion ?? string.Empty);
                cmd.Parameters.AddWithValue("@Tipo", evaluacionBE.tipo.ToString());
                cmd.Parameters.AddWithValue("@Fecha", evaluacionBE.fecha);
                cmd.Parameters.AddWithValue("@PuntajeMaximo", evaluacionBE.puntajeMaximo);
                cmd.Parameters.AddWithValue("@Porcentaje", evaluacionBE.porcentaje);

                con.Open();
                object result = cmd.ExecuteScalar();
                if (result != null)
                    nuevoID = Convert.ToInt32(result);
            }

            return nuevoID;
        }



        public bool actualizarEvaluacion(EvaluacionBE evaluacionBE)
        {
            int filasAfectadas = 0;

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            {
                using (SqlCommand cmd = new SqlCommand("USP_Actualizar_Evaluacion", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@EvaluacionID", evaluacionBE.evaluacionID);
                    cmd.Parameters.AddWithValue("@IdCurso", evaluacionBE.cursoBE.cursoID);
                    cmd.Parameters.AddWithValue("@Titulo", evaluacionBE.titulo);
                    cmd.Parameters.AddWithValue("@Descripcion", evaluacionBE.descripcion);
                    cmd.Parameters.AddWithValue("@Tipo", evaluacionBE.tipo.ToString());
                    cmd.Parameters.AddWithValue("@Fecha", evaluacionBE.fecha);
                    cmd.Parameters.AddWithValue("@PuntajeMaximo", evaluacionBE.puntajeMaximo);
                    cmd.Parameters.AddWithValue("@Porcentaje", evaluacionBE.porcentaje);

                    con.Open();
                    filasAfectadas = cmd.ExecuteNonQuery();
                }
            }

            return filasAfectadas > 0;
        }

        public bool eliminarEvaluacion(int evaluacionID)
        {
            int filasAfectadas = 0;

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            {
                using (SqlCommand cmd = new SqlCommand("USP_Eliminar_Evaluacion", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@EvaluacionID", evaluacionID);

                    con.Open();
                    filasAfectadas = cmd.ExecuteNonQuery();
                }
            }

            return filasAfectadas > 0;
        }

        public List<EvaluacionBE> listarEvaluacionesPorCurso(int idCurso)
        {
            var lista = new List<EvaluacionBE>();

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            using (SqlCommand cmd = new SqlCommand("USP_Listar_EvaluacionesPorCurso", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdCurso", idCurso);

                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new EvaluacionBE
                        {
                            evaluacionID = dr.GetInt32(0),
                            titulo = dr.GetString(1),
                            tipo = Enum.Parse<TipoEvaluacion>(dr.GetString(2), true), // mapea el VARCHAR al enum
                            fecha = dr.GetDateTime(3),
                            puntajeMaximo = dr.GetDecimal(4),
                            porcentaje = dr.GetDecimal(5),
                            cursoBE = new CursoBE
                            {
                                cursoID = idCurso,
                                nombre = dr.GetString(6)
                            }
                        });
                    }
                }
            }

            return lista;
        }
    }
}
