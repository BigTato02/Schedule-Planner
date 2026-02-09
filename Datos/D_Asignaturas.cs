using Entidades;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using static System.Collections.Specialized.BitVector32;

namespace Datos
{
    public class D_Asignaturas
    {
        private readonly D_ConexionBD conexion = new D_ConexionBD();

        public async Task<int> AgregarAsignatura(Asignaturas asignatura)
        {
            string query = "INSERT INTO Asignaturas(NombreAsignatura, Semestre, Codigo, HorasSemanales) VALUES (@Nombre, @Semestre, @Codigo, @HorasSemanales)";
            try
            {
                using (SqlConnection conexion = await this.conexion.Conectar())
                {
                    using (SqlCommand comando = new SqlCommand(query, conexion))
                    {
                        comando.Parameters.Add("@Nombre", System.Data.SqlDbType.VarChar, 100).Value = asignatura.NombreAsignatura;
                        comando.Parameters.Add("@Codigo", System.Data.SqlDbType.VarChar, 20).Value = asignatura.Codigo;
                        comando.Parameters.Add("@Semestre", System.Data.SqlDbType.Int).Value = asignatura.Semestre;
                        comando.Parameters.Add("@HorasSemanales", System.Data.SqlDbType.Int).Value = asignatura.HorasSemanales;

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

        public async Task<bool> UpdateAsignatura(Asignaturas asignatura, string NombreActual)
        {
            string query = @"UPDATE Asignaturas SET NombreAsignatura = @NombreAsignatura, Codigo = @Codigo, Semestre = @Semestre, HorasSemanales = @HorasSemanales
            WHERE NombreAsignatura = @NombreActual;";
            using (SqlConnection conexion = await this.conexion.Conectar())
            {
                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    comando.Parameters.Add("@NombreAsignatura", System.Data.SqlDbType.VarChar, 150).Value = asignatura.NombreAsignatura;
                    comando.Parameters.Add("@Codigo", System.Data.SqlDbType.VarChar, 20).Value = asignatura.Codigo;
                    comando.Parameters.Add("@Semestre", System.Data.SqlDbType.Int).Value = asignatura.Semestre;
                    comando.Parameters.Add("@HorasSemanales", System.Data.SqlDbType.Int).Value = asignatura.HorasSemanales;
                    comando.Parameters.Add("@NombreActual", System.Data.SqlDbType.VarChar, 150).Value = NombreActual;

                    return await comando.ExecuteNonQueryAsync() > 0;
                }
            }
        }

        public async Task<bool> AsignarMateria(string nombreasignatura, int Cedula, string Seccion, int? idUsuario)
        {
            string query = @"INSERT INTO Asignaciones(NombreAsignatura, Cedula, Seccion, IdUsuario) " +
                "VALUES (@NombreAsignatura, @Cedula, @Seccion, @IdUsuario);";
            using (SqlConnection conexion = await this.conexion.Conectar())
            {
                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    comando.Parameters.Add("@NombreAsignatura", System.Data.SqlDbType.VarChar, 150).Value = nombreasignatura;
                    comando.Parameters.Add("@Cedula", System.Data.SqlDbType.Int).Value = Cedula;
                    comando.Parameters.Add("@Seccion", System.Data.SqlDbType.VarChar, 20).Value = Seccion;
                    comando.Parameters.Add("@IdUsuario", System.Data.SqlDbType.Int).Value = (object)idUsuario ?? DBNull.Value;

                    return await comando.ExecuteNonQueryAsync() > 0;
                }
            }
        }

        public async Task<int> CrearAsignacionSinDocente(string nombreAsignatura, string seccion, int? idUsuario)
        {
            string query = @"INSERT INTO Asignaciones(NombreAsignatura, Seccion, IdUsuario) OUTPUT INSERTED.IdAsignacion VALUES (@NombreAsignatura, @Seccion, @IdUsuario);";
            try
            {
                using (SqlConnection conexion = await this.conexion.Conectar())
                {
                    using (SqlCommand comando = new SqlCommand(query, conexion))
                    {
                        comando.Parameters.Add("@NombreAsignatura", System.Data.SqlDbType.VarChar, 150).Value = nombreAsignatura;
                        comando.Parameters.Add("@Seccion", System.Data.SqlDbType.VarChar, 20).Value = seccion;
                        comando.Parameters.Add("@IdUsuario", System.Data.SqlDbType.Int).Value = (object)idUsuario ?? DBNull.Value;

                        object result = await comando.ExecuteScalarAsync();
                        return result != null ? Convert.ToInt32(result) : 0;
                    }
                }
            }
            catch(SqlException ex)
            {
                 throw new Exception("Error al crear asignación vacía: " + ex.Message);
            }
        }

        public async Task<bool> UpdateAsignacion(Asignaturas asignatura)
        {
            string query = @"UPDATE Asignaciones SET Cedula = @Cedula, IdUsuario = @IdUsuario " +
            "WHERE NombreAsignatura = @NombreAsignatura AND Seccion = @Seccion";
            using (SqlConnection conexion = await this.conexion.Conectar())
            {
                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    comando.Parameters.Add("@Cedula", System.Data.SqlDbType.Int).Value = asignatura.CedulaAsignada;
                    comando.Parameters.Add("@NombreAsignatura", System.Data.SqlDbType.VarChar, 150).Value = asignatura.NombreAsignatura;
                    comando.Parameters.Add("@Seccion", System.Data.SqlDbType.VarChar, 20).Value = asignatura.Seccion;
                    comando.Parameters.Add("@IdUsuario", System.Data.SqlDbType.Int).Value = (object)asignatura.IdUsuario ?? DBNull.Value;

                    return await comando.ExecuteNonQueryAsync() > 0;
                }
            }
        }

        public async Task<List<Asignaturas>> ReadAsignaturas()
        {
            string query = "SELECT NombreAsignatura, Semestre, Codigo FROM Asignaturas";
            List<Asignaturas> lista = new List<Asignaturas>();

            using (SqlConnection conexion = await this.conexion.Conectar())
            {
                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    using (SqlDataReader lectura = await comando.ExecuteReaderAsync())
                    {
                        while (await lectura.ReadAsync())
                        {
                            lista.Add(new Asignaturas
                            {
                                NombreAsignatura = lectura.GetString(0),
                                Semestre = lectura.GetInt32(1),
                                Codigo = lectura.IsDBNull(2) ? "SIN-COD" : lectura.GetString(2)
                            });
                        }
                    }
                }
            }
            return lista;
        }

        public async Task<List<Asignaciones>> ReadAsignaciones()
        {
            string query = "SELECT a.IdAsignacion, a.NombreAsignatura, asig.Semestre, a.Seccion, ISNULL(a.Cedula, 0), ISNULL(d.Nombre, ''), ISNULL(d.Apellido, ''), ISNULL(asig.HorasSemanales, 4), ISNULL(u.Nombre, ''), ISNULL(u.Apellido, '') " +
                           "FROM Asignaciones a " +
                           "INNER JOIN Asignaturas asig ON a.NombreAsignatura = asig.NombreAsignatura " +
                           "LEFT JOIN Docentes d ON a.Cedula = d.Cedula " + 
                           "LEFT JOIN Usuarios u ON a.IdUsuario = u.IdUsuario;";
            List<Asignaciones> lista = new List<Asignaciones>();

            using (SqlConnection conexion = await this.conexion.Conectar())
            {
                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    using (SqlDataReader lectura = await comando.ExecuteReaderAsync())
                    {
                        while (await lectura.ReadAsync())
                        {
                            lista.Add(new Asignaciones
                            {
                                IdAsignacion = lectura.GetInt32(0),
                                NombreAsignatura = lectura.GetString(1),
                                Semestre = lectura.GetInt32(2),
                                Seccion = lectura.GetString(3),
                                CedulaAsignada = lectura.GetInt32(4),
                                Nombre = lectura.GetString(5),
                                Apellido = lectura.GetString(6),
                                HorasSemanales = lectura.GetInt32(7),
                                NombreUsuario = lectura.GetString(8),
                                ApellidoUsuario = lectura.GetString(9)
                            });
                        }
                    }
                }
            }
            return lista;
        }

        public async Task<bool> DeleteAsignacion(string nombre, string seccion)
        {
            using (SqlConnection conexion = await this.conexion.Conectar())
            {
                SqlTransaction transaction = conexion.BeginTransaction();
                try
                {
                    string queryId = "SELECT IdAsignacion FROM Asignaciones WHERE NombreAsignatura = @NombreAsignatura AND Seccion = @Seccion";
                    int idAsignacion = 0;
                    
                    using (SqlCommand cmdId = new SqlCommand(queryId, conexion, transaction))
                    {
                        cmdId.Parameters.AddWithValue("@NombreAsignatura", nombre);
                        cmdId.Parameters.AddWithValue("@Seccion", seccion);
                        object result = await cmdId.ExecuteScalarAsync();
                        if (result != null) idAsignacion = Convert.ToInt32(result);
                    }
                    
                    if (idAsignacion == 0) 
                    {
                        transaction.Rollback();
                        return false;
                    }

                    string queryHorarios = "DELETE FROM Horarios WHERE IdAsignacion = @Id";
                    using (SqlCommand cmdHor = new SqlCommand(queryHorarios, conexion, transaction))
                    {
                        cmdHor.Parameters.AddWithValue("@Id", idAsignacion);
                        await cmdHor.ExecuteNonQueryAsync();
                    }

                    string queryAsig = "DELETE FROM Asignaciones WHERE IdAsignacion = @Id";
                    using (SqlCommand cmdAsig = new SqlCommand(queryAsig, conexion, transaction))
                    {
                        cmdAsig.Parameters.AddWithValue("@Id", idAsignacion);
                        int rows = await cmdAsig.ExecuteNonQueryAsync();
                        
                        if (rows > 0)
                        {
                            transaction.Commit();
                            return true;
                        }
                        else
                        {
                            transaction.Rollback();
                            return false;
                        }
                    }
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }
    }
}
