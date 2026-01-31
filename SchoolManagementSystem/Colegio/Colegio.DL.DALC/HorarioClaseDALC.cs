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
    public class HorarioClaseDALC
    {
        public List<HorarioClaseBE> listarHorarios()
        {
            List<HorarioClaseBE> lista = new List<HorarioClaseBE>();

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            {
                using (SqlCommand cmd = new SqlCommand("USP_Listar_HorariosClase", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            HorarioClaseBE horarioBE = new HorarioClaseBE
                            {
                                horarioID = dr.GetInt32(0),
                                cursoID = dr.GetInt32(1),
                                nombreCurso = dr.GetString(2),
                                aulaID = dr.GetInt32(3),
                                nombreAula = dr.GetString(4),
                                // el SP devuelve dia_semana como string (ej: "Lunes,Jueves,Viernes")
                                diasSemana = dr.GetString(5).Split(',').ToList(),
                                HoraInicio = dr.GetTimeSpan(6),
                                HoraFin = dr.GetTimeSpan(7)
                            };

                            lista.Add(horarioBE);
                        }
                    }
                }
            }

            return lista;
        }

        public int insertarHorario(HorarioClaseBE horarioBE)
        {
            int nuevoID = 0;

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            {
                using (SqlCommand cmd = new SqlCommand("USP_Insertar_HorarioClase", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@IdCurso", horarioBE.cursoID);
                    cmd.Parameters.AddWithValue("@IdAula", horarioBE.aulaID);
                    cmd.Parameters.AddWithValue("@DiasSemana", string.Join(",", horarioBE.diasSemana));
                    cmd.Parameters.AddWithValue("@HoraInicio", horarioBE.HoraInicio);
                    cmd.Parameters.AddWithValue("@HoraFin", horarioBE.HoraFin);

                    con.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                        nuevoID = Convert.ToInt32(result);
                }
            }

            return nuevoID;
        }

        public bool eliminarHorario(int horarioID)
        {
            int filasAfectadas = 0;

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            {
                using (SqlCommand cmd = new SqlCommand("USP_Eliminar_HorarioClase", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@HorarioID", horarioID);

                    con.Open();
                    filasAfectadas = cmd.ExecuteNonQuery();
                }
            }

            return filasAfectadas > 0;
        }

        public bool actualizarHorario(HorarioClaseBE horarioBE)
        {
            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            using (SqlCommand cmd = new SqlCommand("USP_Actualizar_HorarioClase", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@HorarioID", horarioBE.horarioID);
                cmd.Parameters.AddWithValue("@IdCurso", horarioBE.cursoID);
                cmd.Parameters.AddWithValue("@IdAula", horarioBE.aulaID);
                cmd.Parameters.AddWithValue("@DiasSemana", string.Join(",", horarioBE.diasSemana));
                cmd.Parameters.AddWithValue("@HoraInicio", horarioBE.HoraInicio);
                cmd.Parameters.AddWithValue("@HoraFin", horarioBE.HoraFin);

                con.Open();
                object result = cmd.ExecuteScalar();

                return result != null && Convert.ToInt32(result) == 1;
            }
        }
    }
}
