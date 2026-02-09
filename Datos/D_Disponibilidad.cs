using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient; 
using Entidades;
using System.Threading.Tasks;

namespace Datos
{
    public class D_Disponibilidad
    {
        private readonly D_ConexionBD _conexion = new D_ConexionBD();

        public D_Disponibilidad()
        {
        }

        public List<DisponibilidadDocente> GetDisponibilidadPorDocente(int cedula)
        {
            var lista = new List<DisponibilidadDocente>();

            using (var conn = _conexion.Conectar().GetAwaiter().GetResult()) 
            {
                string query = "SELECT Id, DocenteId, DiaSemana, HoraInicio, HoraFin FROM DisponibilidadDocente WHERE DocenteId = @DocenteId";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@DocenteId", cedula);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new DisponibilidadDocente
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                CedulaDocente = Convert.ToInt32(reader["DocenteId"]),
                                DiaSemana = reader["DiaSemana"].ToString(),
                                HoraInicio = (TimeSpan)reader["HoraInicio"],
                                HoraFin = (TimeSpan)reader["HoraFin"]
                            });
                        }
                    }
                }
            }

            return lista;
        }

        public void InsertarDisponibilidad(DisponibilidadDocente disp)
        {
            using (var conn = _conexion.Conectar().GetAwaiter().GetResult())
            {
                string query = "INSERT INTO DisponibilidadDocente (DocenteId, DiaSemana, HoraInicio, HoraFin) VALUES (@DocenteId, @DiaSemana, @HoraInicio, @HoraFin)";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@DocenteId", disp.CedulaDocente);
                    cmd.Parameters.AddWithValue("@DiaSemana", disp.DiaSemana);
                    cmd.Parameters.AddWithValue("@HoraInicio", disp.HoraInicio);
                    cmd.Parameters.AddWithValue("@HoraFin", disp.HoraFin);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void EliminarPorDocente(int cedula)
        {
            using (var conn = _conexion.Conectar().GetAwaiter().GetResult())
            {
                string query = "DELETE FROM DisponibilidadDocente WHERE DocenteId = @DocenteId";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@DocenteId", cedula);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public async Task<bool> VerificarDisponibilidad(int cedula, int idPeriodo)
        {
            using (var conn = await _conexion.Conectar())
            {
                string query = @"
                    SELECT COUNT(*)
                    FROM DisponibilidadDocente d
                    INNER JOIN Periodos p ON d.DiaSemana = p.DiaSemana
                    WHERE d.DocenteId = @Cedula
                      AND p.IdPeriodo = @IdPeriodo
                      AND d.HoraInicio <= p.HoraInicio
                      AND d.HoraFin >= p.HoraFin";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Cedula", cedula);
                    cmd.Parameters.AddWithValue("@IdPeriodo", idPeriodo);

                    int count = (int)await cmd.ExecuteScalarAsync();
                    return count > 0;
                }
            }
        }
    }
}
