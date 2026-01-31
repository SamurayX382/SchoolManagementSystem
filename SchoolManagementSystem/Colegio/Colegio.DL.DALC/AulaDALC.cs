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
    public class AulaDALC
    {
        public List<AulaBE> listarAulas()
        {
            List<AulaBE> lista = new List<AulaBE>();

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            {
                using (SqlCommand cmd = new SqlCommand("USP_Listar_Aulas", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            AulaBE aulaBE = new AulaBE
                            {
                                aulaID = dr.GetInt32(0),
                                Nombre = dr.GetString(1),
                                Capacidad = dr.GetInt32(2),
                                Tipo = Enum.Parse<TipoAula>(dr.GetString(3).Replace(" ", ""), true),
                                Estado = Enum.Parse<EstadoAula>(dr.GetString(4), true)
                            };

                            lista.Add(aulaBE);
                        }
                    }
                }
            }

            return lista;
        }

        public int insertarAula(AulaBE aulaBE)
        {
            int nuevoID = 0;

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            {
                using (SqlCommand cmd = new SqlCommand("USP_Insertar_Aula", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Nombre", aulaBE.Nombre);
                    cmd.Parameters.AddWithValue("@Capacidad", aulaBE.Capacidad);
                    cmd.Parameters.AddWithValue("@Tipo", aulaBE.Tipo.ToString().Replace("ClaseGeneral", "Clase General"));
                    cmd.Parameters.AddWithValue("@Estado", aulaBE.Estado.ToString());

                    con.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                        nuevoID = Convert.ToInt32(result);
                }
            }

            return nuevoID;
        }

        public bool eliminarAula(int aulaID)
        {
            int filasAfectadas = 0;

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            {
                using (SqlCommand cmd = new SqlCommand("USP_Eliminar_Aula", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@AulaID", aulaID);

                    con.Open();
                    filasAfectadas = cmd.ExecuteNonQuery();
                }
            }

            return filasAfectadas > 0;
        }

        public bool actualizarAula(AulaBE aulaBE)
        {
            int filasAfectadas = 0;

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            {
                using (SqlCommand cmd = new SqlCommand("USP_Actualizar_Aula", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@AulaID", aulaBE.aulaID);
                    cmd.Parameters.AddWithValue("@Nombre", aulaBE.Nombre);
                    cmd.Parameters.AddWithValue("@Capacidad", aulaBE.Capacidad);
                    cmd.Parameters.AddWithValue("@Tipo", aulaBE.Tipo.ToString().Replace("ClaseGeneral", "Clase General"));
                    cmd.Parameters.AddWithValue("@Estado", aulaBE.Estado.ToString());

                    con.Open();
                    filasAfectadas = cmd.ExecuteNonQuery();
                }
            }

            return filasAfectadas > 0;
        }
    }
}
