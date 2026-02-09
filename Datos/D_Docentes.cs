using Entidades;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class D_Docentes
    {
        private readonly D_ConexionBD conexion = new D_ConexionBD();

        public async Task<int> AgregarDocente(Docentes docente)
        {
            string query = "INSERT INTO Docentes(nombre, apellido, cedula, Disponibilidad) VALUES (@Nombre, @Apellido, @Cedula, @Disponibilidad)";
            try
            {
                using (SqlConnection conexion = await this.conexion.Conectar())
                {
                    using (SqlCommand comando = new SqlCommand(query, conexion))
                    {
                        comando.Parameters.Add("@Nombre", System.Data.SqlDbType.VarChar, 100).Value = docente.Nombre;
                        comando.Parameters.Add("@Apellido", System.Data.SqlDbType.VarChar, 100).Value = docente.Apellido;
                        comando.Parameters.Add("@Cedula", System.Data.SqlDbType.Int).Value = docente.Cedula;
                        comando.Parameters.Add("@Disponibilidad", System.Data.SqlDbType.VarChar, 20).Value = docente.Disponibilidad;

                        return await comando.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (SqlException ex) when ((ex.Number == 2627) || (ex.Number == 2601))
            {
                throw new DuplicateNameException(ex.Message);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al agregar docente. \nTipo: SQL. \nDetalles del error: " + ex.Message);
            }
        }

        public async Task<bool> UpdateDocente(Docentes docente)
        {
            string query = @"UPDATE Docentes SET Nombre = @Nombre, Apellido = @Apellido, Disponibilidad = @Disponibilidad
            WHERE Cedula = @Cedula;";
            using (SqlConnection conexion = await this.conexion.Conectar())
            {
                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    comando.Parameters.Add("@Nombre", System.Data.SqlDbType.VarChar, 100).Value = docente.Nombre;
                    comando.Parameters.Add("@Apellido", System.Data.SqlDbType.VarChar, 100).Value = docente.Apellido;
                    comando.Parameters.Add("@Cedula", System.Data.SqlDbType.Int).Value = docente.Cedula;
                    comando.Parameters.Add("@Disponibilidad", System.Data.SqlDbType.VarChar, 20).Value = docente.Disponibilidad;

                    return await comando.ExecuteNonQueryAsync() > 0;
                }
            }
        }

        public async Task<List<Docentes>> ReadDocentes()
        {
            string query = "Select Nombre, Apellido, Cedula, Disponibilidad From Docentes;";
            List<Docentes> lista = new List<Docentes>();

            using (SqlConnection conexion = await this.conexion.Conectar())
            {
                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    using (SqlDataReader lectura = await comando.ExecuteReaderAsync())
                    {
                        while (await lectura.ReadAsync())
                        {
                            lista.Add(new Docentes
                            {
                                Nombre = lectura.GetString(0),
                                Apellido = lectura.GetString(1),
                                Cedula = lectura.GetInt32(2),
                                Disponibilidad = lectura.GetString(3)
                            });
                        }
                    }
                }
            }
            return lista;
        }

        public async Task<bool> DeleteDocente(int cedula)
        {
            using (SqlConnection conexion = await this.conexion.Conectar())
            {
                SqlTransaction transaction = null!;

                try
                {
                    transaction = conexion.BeginTransaction();

                    string queryHorario = "DELETE h FROM Horarios AS h " +
                                          "INNER JOIN Asignaciones AS a ON h.IdAsignacion = a.IdAsignacion " +
                                          "WHERE a.Cedula = @Cedula;";
                    using (SqlCommand comandoAsignaciones = new SqlCommand(queryHorario, conexion, transaction))
                    {
                        comandoAsignaciones.Parameters.Add("@Cedula", System.Data.SqlDbType.Int).Value = cedula;
                        await comandoAsignaciones.ExecuteNonQueryAsync();
                    }

                    string queryAsignaciones = "DELETE FROM Asignaciones WHERE Cedula = @Cedula";
                    using (SqlCommand comandoAsignaciones = new SqlCommand(queryAsignaciones, conexion, transaction))
                    {
                        comandoAsignaciones.Parameters.Add("@Cedula", System.Data.SqlDbType.Int).Value = cedula;
                        await comandoAsignaciones.ExecuteNonQueryAsync();
                    }

                    string queryDocente = "DELETE FROM Docentes WHERE Cedula = @Cedula";
                    using (SqlCommand comandoDocente = new SqlCommand(queryDocente, conexion, transaction))
                    {
                        comandoDocente.Parameters.Add("@Cedula", System.Data.SqlDbType.Int).Value = cedula;
                        int filasAfectadas = await comandoDocente.ExecuteNonQueryAsync();

                        if (filasAfectadas == 0)
                        {
                            transaction.Rollback();
                            return false;
                        }
                    }

                    transaction.Commit();
                    return true;
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    return false;
                }
            }
        }
    }
}