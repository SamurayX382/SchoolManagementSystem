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
    public class CursoEstudianteDALC
    {
        // Listar relaciones curso-estudiante
        public List<CursoEstudianteBE> listarCursosEstudiante()
        {
            var lista = new List<CursoEstudianteBE>();

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            using (SqlCommand cmd = new SqlCommand("USP_Listar_CursosEstudiante", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        var cursoEstudianteBE = new CursoEstudianteBE
                        {
                            IdCurso = dr.GetInt32(0),
                            NombreCurso = dr.IsDBNull(1) ? "" : dr.GetString(1),
                            IdEstudiante = dr.GetInt32(2),
                            NombreCompletoEstudiante = dr.IsDBNull(3) ? "" : dr.GetString(3)
                        };

                        lista.Add(cursoEstudianteBE);
                    }
                }
            }

            return lista;
        }

        // Insertar relación curso-estudiante
        public int insertarCursoEstudiante(CursoEstudianteBE cursoEstudianteBE)
        {
            int filasAfectadas = 0;

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            using (SqlCommand cmd = new SqlCommand("USP_Insertar_CursoEstudiante", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@IdCurso", cursoEstudianteBE.IdCurso);
                cmd.Parameters.AddWithValue("@IdEstudiante", cursoEstudianteBE.IdEstudiante);

                con.Open();
                filasAfectadas = cmd.ExecuteNonQuery();
            }

            return filasAfectadas;
        }

        // Eliminar relación curso-estudiante
        public bool eliminarCursoEstudiante(int idCurso, int idEstudiante)
        {
            int filasAfectadas = 0;

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            using (SqlCommand cmd = new SqlCommand("USP_Eliminar_CursoEstudiante", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@IdCurso", idCurso);
                cmd.Parameters.AddWithValue("@IdEstudiante", idEstudiante);

                con.Open();
                filasAfectadas = cmd.ExecuteNonQuery();
            }

            return filasAfectadas > 0;
        }
    }
}
