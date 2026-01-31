using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Colegio.BL.BE;

namespace Colegio.DL.DALC
{
    public class CursoProfesorDALC
    {
        // Listar todos los cursos-profesor (para administrador)
        public List<CursoProfesorBE> listarCursosProfesor()
        {
            var lista = new List<CursoProfesorBE>();

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            using (SqlCommand cmd = new SqlCommand("USP_Listar_CursosProfesor", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new CursoProfesorBE
                        {
                            IdCurso = dr.GetInt32(0),
                            NombreCurso = dr.IsDBNull(1) ? "" : dr.GetString(1),
                            IdProfesor = dr.GetInt32(2),
                            NombreCompletoProfesor = dr.IsDBNull(3) ? "" : dr.GetString(3),
                            FechaAsignacion = dr.IsDBNull(4) ? DateTime.MinValue : dr.GetDateTime(4)
                        });
                    }
                }
            }

            return lista;
        }

        // Listar cursos de un profesor específico (para ProfesorHome)
        public List<CursoProfesorBE> listarCursosPorProfesor(int idProfesor)
        {
            var lista = new List<CursoProfesorBE>();

            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            using (SqlCommand cmd = new SqlCommand("USP_Listar_CursosPorProfesor", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdProfesor", idProfesor);
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new CursoProfesorBE
                        {
                            IdCurso = dr.GetInt32(0),
                            NombreCurso = dr.IsDBNull(1) ? "" : dr.GetString(1),
                            IdProfesor = dr.GetInt32(2),
                            NombreCompletoProfesor = dr.IsDBNull(3) ? "" : dr.GetString(3),
                            FechaAsignacion = dr.IsDBNull(4) ? DateTime.MinValue : dr.GetDateTime(4)
                        });
                    }
                }
            }

            return lista;
        }

        public int insertarCursoProfesor(CursoProfesorBE cursoProfesorBE)
        {
            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            using (SqlCommand cmd = new SqlCommand("USP_Insertar_CursoProfesor", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdCurso", cursoProfesorBE.IdCurso);
                cmd.Parameters.AddWithValue("@IdProfesor", cursoProfesorBE.IdProfesor);
                cmd.Parameters.AddWithValue("@FechaAsignacion", cursoProfesorBE.FechaAsignacion);

                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public bool eliminarCursoProfesor(int idCurso, int idProfesor)
        {
            using (SqlConnection con = Conexion.GetConnectionColegioBD())
            using (SqlCommand cmd = new SqlCommand("USP_Eliminar_CursoProfesor", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdCurso", idCurso);
                cmd.Parameters.AddWithValue("@IdProfesor", idProfesor);

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

    }
}
