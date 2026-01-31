using Colegio.BL.BE;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Colegio.DL.DALC
{
    public class ArchivoEvaluacionDALC
    {
        public List<ArchivoEvaluacionBE> listarArchivosEvaluacion()
        {
            List<ArchivoEvaluacionBE> lista = new List<ArchivoEvaluacionBE>();

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            {
                using (SqlCommand cmd = new SqlCommand("USP_Listar_ArchivosEvaluacion", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            ArchivoEvaluacionBE archivoBE = new ArchivoEvaluacionBE
                            {
                                IdArchivo = dr.GetInt32(0),
                                evaluacionBE = new EvaluacionBE
                                {
                                    evaluacionID = dr.GetInt32(1)
                                },
                                NombreOriginal = dr.GetString(2),
                                RutaArchivo = dr.GetString(3),
                                TipoArchivo = dr.GetString(4),
                                FechaSubida = dr.GetDateTime(5)
                            };

                            lista.Add(archivoBE);
                        }
                    }
                }
            }

            return lista;
        }

        public int insertarArchivoEvaluacion(ArchivoEvaluacionBE archivoBE)
        {
            int nuevoID = 0;

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            {
                using (SqlCommand cmd = new SqlCommand("USP_Insertar_ArchivoEvaluacion", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@IdEvaluacion", archivoBE.evaluacionBE.evaluacionID);
                    cmd.Parameters.AddWithValue("@NombreOriginal", archivoBE.NombreOriginal);
                    cmd.Parameters.AddWithValue("@RutaArchivo", archivoBE.RutaArchivo);
                    cmd.Parameters.AddWithValue("@TipoArchivo", archivoBE.TipoArchivo);
                    cmd.Parameters.AddWithValue("@FechaSubida", archivoBE.FechaSubida);

                    con.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                        nuevoID = Convert.ToInt32(result);
                }
            }

            return nuevoID;
        }

        public bool actualizarArchivoEvaluacion(ArchivoEvaluacionBE archivoBE)
        {
            int filasAfectadas = 0;

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            {
                using (SqlCommand cmd = new SqlCommand("USP_Actualizar_ArchivoEvaluacion", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@IdArchivo", archivoBE.IdArchivo);
                    cmd.Parameters.AddWithValue("@IdEvaluacion", archivoBE.evaluacionBE.evaluacionID);
                    cmd.Parameters.AddWithValue("@NombreOriginal", archivoBE.NombreOriginal);
                    cmd.Parameters.AddWithValue("@RutaArchivo", archivoBE.RutaArchivo);
                    cmd.Parameters.AddWithValue("@TipoArchivo", archivoBE.TipoArchivo);
                    cmd.Parameters.AddWithValue("@FechaSubida", archivoBE.FechaSubida);

                    con.Open();
                    filasAfectadas = cmd.ExecuteNonQuery();
                }
            }

            return filasAfectadas > 0;
        }

        public bool eliminarArchivoEvaluacion(int idArchivo)
        {
            int filasAfectadas = 0;

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            {
                using (SqlCommand cmd = new SqlCommand("USP_Eliminar_ArchivoEvaluacion", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdArchivo", idArchivo);

                    con.Open();
                    filasAfectadas = cmd.ExecuteNonQuery();
                }
            }

            return filasAfectadas > 0;
        }
    }
}
