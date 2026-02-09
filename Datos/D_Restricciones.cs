using Entidades;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Datos
{
    public class D_Restricciones
    {
        private readonly D_ConexionBD conexion = new D_ConexionBD();

        public async Task<List<Restricciones>> ReadRestricciones()
        {
            List<Restricciones> lista = new List<Restricciones>();
            string query = "SELECT IdRestriccion, TipoObjetivo, IdObjetivo, IdPeriodo FROM Restricciones";

            using (SqlConnection conn = await conexion.Conectar())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            lista.Add(new Restricciones
                            {
                                IdRestriccion = reader.GetInt32(0),
                                TipoObjetivo = reader.GetString(1),
                                IdObjetivo = reader.GetInt32(2),
                                IdPeriodo = reader.GetInt32(3)
                            });
                        }
                    }
                }
            }
            return lista;
        }

        public async Task<int> AgregarRestriccion(Restricciones restriccion)
        {
            string query = "INSERT INTO Restricciones (TipoObjetivo, IdObjetivo, IdPeriodo) VALUES (@Tipo, @IdObj, @IdPeriodo)";
            
            using (SqlConnection conn = await conexion.Conectar())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Tipo", restriccion.TipoObjetivo);
                    cmd.Parameters.AddWithValue("@IdObj", restriccion.IdObjetivo);
                    cmd.Parameters.AddWithValue("@IdPeriodo", restriccion.IdPeriodo);

                    return await cmd.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<bool> VerificarRestriccionDocente(int idObjetivo, int idPeriodo)
        {
            string query = "SELECT COUNT(*) FROM Restricciones WHERE TipoObjetivo = 'Docente' AND IdObjetivo = @IdObj AND IdPeriodo = @IdPer";
            
            using (SqlConnection conn = await conexion.Conectar())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@IdObj", idObjetivo);
                    cmd.Parameters.AddWithValue("@IdPer", idPeriodo);

                    object result = await cmd.ExecuteScalarAsync();
                    int count = result != null ? Convert.ToInt32(result) : 0;
                    return count > 0;
                }
            }
        }
    }
}
