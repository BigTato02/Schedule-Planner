using Entidades;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace Datos
{
    public class D_Periodos
    {
        private readonly D_ConexionBD conexion = new D_ConexionBD();

        public async Task<List<Periodos>> ReadPeriodos()
        {
            List<Periodos> lista = new List<Periodos>();
            string query = "SELECT IdPeriodo, DiaSemana, HoraInicio, HoraFin, Turno FROM Periodos ORDER BY CASE DiaSemana WHEN 'Lunes' THEN 1 WHEN 'Martes' THEN 2 WHEN 'Miercoles' THEN 3 WHEN 'Jueves' THEN 4 WHEN 'Viernes' THEN 5 END, HoraInicio";

            using (SqlConnection conn = await conexion.Conectar())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            lista.Add(new Periodos
                            {
                                IdPeriodo = reader.GetInt32(0),
                                DiaSemana = reader.GetString(1),
                                HoraInicio = reader.GetTimeSpan(2),
                                HoraFin = reader.GetTimeSpan(3),
                                Turno = reader.GetString(reader.GetOrdinal("Turno"))
                            });
                        }
                    }
                }
            }
            return lista;
        }

        public async Task<bool> InicializarPeriodosDefecto()
        {
            try
            {
                using (SqlConnection conn = await conexion.Conectar())
                {
                    var bloques = new List<(TimeSpan Ini, TimeSpan Fin, string Turno)>
                    {
                        (new TimeSpan(7,0,0), new TimeSpan(7,45,0), "Mañana"),
                        (new TimeSpan(7,45,0), new TimeSpan(8,30,0), "Mañana"),
                        (new TimeSpan(8,30,0), new TimeSpan(9,15,0), "Mañana"), 
                        (new TimeSpan(9,15,0), new TimeSpan(10,0,0), "Mañana"),
                        (new TimeSpan(10,0,0), new TimeSpan(10,45,0), "Mañana"),
                        (new TimeSpan(10,45,0), new TimeSpan(11,30,0), "Mañana"),
                        (new TimeSpan(11,30,0), new TimeSpan(12,15,0), "Mañana"),

                        (new TimeSpan(13,0,0), new TimeSpan(13,45,0), "Tarde"),
                        (new TimeSpan(13,45,0), new TimeSpan(14,30,0), "Tarde"),
                        (new TimeSpan(14,30,0), new TimeSpan(15,15,0), "Tarde"),
                        (new TimeSpan(15,15,0), new TimeSpan(16,0,0), "Tarde"),
                        (new TimeSpan(16,0,0), new TimeSpan(16,45,0), "Tarde"),
                        (new TimeSpan(16,45,0), new TimeSpan(17,30,0), "Tarde")
                    };
                    
                    string fixQuery = "UPDATE Periodos SET HoraInicio = '08:30:00', HoraFin = '09:15:00' WHERE HoraInicio = '08:40:00'";
                    using (SqlCommand cmdFix = new SqlCommand(fixQuery, conn))
                    {
                        await cmdFix.ExecuteNonQueryAsync();
                    }
                    
                    string[] dias = { "Lunes", "Martes", "Miercoles", "Jueves", "Viernes", "Sabado" };
                    int insertados = 0;

                    foreach (var dia in dias)
                    {
                        foreach (var b in bloques)
                        {
                            string check = "SELECT COUNT(*) FROM Periodos WHERE DiaSemana = @Dia AND HoraInicio = @Ini";
                            using (SqlCommand cmd = new SqlCommand(check, conn))
                            {
                                cmd.Parameters.AddWithValue("@Dia", dia);
                                cmd.Parameters.AddWithValue("@Ini", b.Ini);
                                int exists = (int)await cmd.ExecuteScalarAsync();
                                
                                if (exists == 0)
                                {
                                    string insert = "INSERT INTO Periodos (DiaSemana, HoraInicio, HoraFin, Turno) VALUES (@Dia, @Ini, @Fin, @Turno)";
                                    using (SqlCommand cmdIns = new SqlCommand(insert, conn))
                                    {
                                        cmdIns.Parameters.AddWithValue("@Dia", dia);
                                        cmdIns.Parameters.AddWithValue("@Ini", b.Ini);
                                        cmdIns.Parameters.AddWithValue("@Fin", b.Fin);
                                        cmdIns.Parameters.AddWithValue("@Turno", b.Turno);
                                        await cmdIns.ExecuteNonQueryAsync();
                                        insertados++;
                                    }
                                }
                            }
                        }
                    }
                    return insertados > 0;
                }
            }
            catch 
            {
                return false;
            }
        }
    }
}
