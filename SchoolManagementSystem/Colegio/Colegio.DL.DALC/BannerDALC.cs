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
    public class BannerDALC
    {
        public List<BannerBE> listarBanner()
        {
            List<BannerBE> lista = new List<BannerBE>();

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            {
                using (SqlCommand cmd = new SqlCommand("USP_Listar_Banners", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            BannerBE bannerBE = new BannerBE
                            {
                                IdBanner = dr.GetInt32(0),
                                Titulo = dr.IsDBNull(1) ? null : dr.GetString(1),
                                Descripcion = dr.IsDBNull(2) ? null : dr.GetString(2),
                                RutaImagen = dr.GetString(3),
                                FechaInicio = dr.IsDBNull(4) ? (DateTime?)null : dr.GetDateTime(4),
                                FechaFin = dr.IsDBNull(5) ? (DateTime?)null : dr.GetDateTime(5),
                                Estado = dr.IsDBNull(6)
                                    ? EstadoBanner.Activo
                                    : dr.GetString(6).ToLower() == "activo"
                                        ? EstadoBanner.Activo
                                        : EstadoBanner.Inactivo
                            };

                            lista.Add(bannerBE);
                        }
                    }
                }
            }

            return lista;
        }

        public int insertarBanner(BannerBE bannerBE)
        {
            int nuevoID = 0;

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            {
                using (SqlCommand cmd = new SqlCommand("USP_Insertar_Banner", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Titulo", (object)bannerBE.Titulo ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Descripcion", (object)bannerBE.Descripcion ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@RutaImagen", bannerBE.RutaImagen);
                    cmd.Parameters.AddWithValue("@FechaInicio", (object)bannerBE.FechaInicio ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@FechaFin", (object)bannerBE.FechaFin ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Estado", bannerBE.Estado.ToString().ToLower());

                    con.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                        nuevoID = Convert.ToInt32(result);
                }
            }

            return nuevoID;
        }

        public bool eliminarBanner(int idBanner)
        {
            int filasAfectadas = 0;

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            {
                using (SqlCommand cmd = new SqlCommand("USP_Eliminar_Banner", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdBanner", idBanner);

                    con.Open();
                    filasAfectadas = cmd.ExecuteNonQuery();
                }
            }

            return filasAfectadas > 0;
        }

        public bool actualizarBanner(BannerBE bannerBE)
        {
            int filasAfectadas = 0;

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            {
                using (SqlCommand cmd = new SqlCommand("USP_Actualizar_Banner", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@IdBanner", bannerBE.IdBanner);
                    cmd.Parameters.AddWithValue("@Titulo", (object)bannerBE.Titulo ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Descripcion", (object)bannerBE.Descripcion ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@RutaImagen", bannerBE.RutaImagen);
                    cmd.Parameters.AddWithValue("@FechaInicio", (object)bannerBE.FechaInicio ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@FechaFin", (object)bannerBE.FechaFin ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Estado", bannerBE.Estado.ToString().ToLower());

                    con.Open();
                    filasAfectadas = cmd.ExecuteNonQuery();
                }
            }

            return filasAfectadas > 0;
        }
    }
}
