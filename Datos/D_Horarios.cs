using Entidades;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Datos
{
    public class D_Horarios
    {
        private readonly D_ConexionBD conexion = new D_ConexionBD();

        public async Task<bool> InsertarHorariosMasivos(List<Horarios> listaHorarios)
        {
            using (SqlConnection conn = await conexion.Conectar())
            {
                SqlTransaction transaction = conn.BeginTransaction();
                try
                {
                    string insertQuery = "INSERT INTO Horarios (IdAsignacion, IdPeriodo) VALUES (@IdAsig, @IdPer)";

                    foreach (var horario in listaHorarios)
                    {
                        using (SqlCommand cmd = new SqlCommand(insertQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@IdAsig", horario.IdAsignacion);
                            cmd.Parameters.AddWithValue("@IdPer", horario.IdPeriodo);

                            await cmd.ExecuteNonQueryAsync();
                        }
                    }

                    transaction.Commit();
                    return true;
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw; 
                }
            }
        }

        public async Task<int> InsertarHorarioIndividual(Horarios horario)
        {
            string query = "INSERT INTO Horarios (IdAsignacion, IdPeriodo) OUTPUT INSERTED.IdHorario VALUES (@IdAsig, @IdPer)";
            using (SqlConnection conn = await conexion.Conectar())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@IdAsig", horario.IdAsignacion);
                    cmd.Parameters.AddWithValue("@IdPer", horario.IdPeriodo);

                    object result = await cmd.ExecuteScalarAsync();
                    return result != null ? Convert.ToInt32(result) : 0;
                }
            }
        }

        public async Task<List<Horarios>> GetHorariosDetallados()
        {
            List<Horarios> lista = new List<Horarios>();
            string query = @"
                SELECT 
                    H.IdHorario, H.IdAsignacion, H.IdPeriodo,
                    P.DiaSemana, P.HoraInicio, P.HoraFin, 
                    ISNULL(D.Nombre, '') + ' ' + ISNULL(D.Apellido, '') as Docente,
                    A.NombreAsignatura,
                    A.Codigo,
                    Asig.Seccion
                FROM Horarios H
                INNER JOIN Periodos P ON H.IdPeriodo = P.IdPeriodo
                INNER JOIN Asignaciones Asig ON H.IdAsignacion = Asig.IdAsignacion
                INNER JOIN Asignaturas A ON Asig.NombreAsignatura = A.NombreAsignatura
                LEFT JOIN Docentes D ON Asig.Cedula = D.Cedula
                ORDER BY P.DiaSemana, P.HoraInicio";

            using (SqlConnection conn = await conexion.Conectar())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            lista.Add(new Horarios
                            {
                                IdHorario = reader.GetInt32(0),
                                IdAsignacion = reader.GetInt32(1),
                                IdPeriodo = reader.GetInt32(2),
                                DiaSemana = reader.GetString(3),
                                HoraInicio = reader.GetTimeSpan(4),
                                HoraFin = reader.GetTimeSpan(5),
                                NombreDocente = reader.GetString(6),
                                NombreAsignatura = reader.GetString(7),
                                CodigoAsignatura = reader.GetString(8),
                                Seccion = reader.GetString(9)
                            });
                        }
                    }
                }
            }
            return lista;
        }

        public async Task<bool> VerificarCruceDocente(int cedula, int idPeriodo)
        {
            string query = @"
                SELECT COUNT(*) 
                FROM Horarios H
                INNER JOIN Asignaciones A ON H.IdAsignacion = A.IdAsignacion
                WHERE A.Cedula = @Cedula AND H.IdPeriodo = @IdPeriodo";

            using (SqlConnection conn = await conexion.Conectar())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Cedula", cedula);
                    cmd.Parameters.AddWithValue("@IdPeriodo", idPeriodo);

                    int count = (int)await cmd.ExecuteScalarAsync();
                    return count > 0;
                }
            }
        }

        public async Task<bool> EliminarHorario(int idHorario)
        {
            string query = "DELETE FROM Horarios WHERE IdHorario = @Id";
            using (SqlConnection conn = await conexion.Conectar())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", idHorario);
                    int rows = await cmd.ExecuteNonQueryAsync();
                    return rows > 0;
                }
            }
        }

        public async Task<bool> EliminarTodosLosHorarios()
        {
            string query = "DELETE FROM Horarios";

            using (SqlConnection conn = await conexion.Conectar())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    await cmd.ExecuteNonQueryAsync();
                    return true;
                }
            }
        }
        public async Task<bool> EliminarHorariosPorSeccion(int semestre, string seccion)
        {
            string query = @"
                DELETE H
                FROM Horarios H
                INNER JOIN Asignaciones A ON H.IdAsignacion = A.IdAsignacion
                INNER JOIN Asignaturas ASIG ON A.NombreAsignatura = ASIG.NombreAsignatura
                WHERE ASIG.Semestre = @Semestre AND A.Seccion = @Seccion";

            using (SqlConnection conn = await conexion.Conectar())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Semestre", semestre);
                    cmd.Parameters.AddWithValue("@Seccion", seccion);
                    await cmd.ExecuteNonQueryAsync();
                    return true;
                }
            }
        }
    }
}
