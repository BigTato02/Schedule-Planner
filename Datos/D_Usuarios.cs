using Entidades;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class D_Usuarios
    {
        private readonly D_ConexionBD conexion = new D_ConexionBD();

        public async Task<Sesion?> IniciarSesion(Usuarios usuario)
        {
            string query = @"Select u.IdUsuario, u.Usuario, u.Nombre, u.Apellido, u.Email, u.Cedula, u.Telefono, u.Genero, r.Rol AS Rol from Usuarios u
            Join Roles r ON r.IdRol = u.IdRol
            WHERE Usuario = @Usuario AND Clave = @Clave;";
            using (SqlConnection conexion = await this.conexion.Conectar())
            {
                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    string contraseñaEncriptada = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(usuario.Contraseña)));

                    comando.Parameters.Add("@Usuario", System.Data.SqlDbType.VarChar, 50).Value = usuario.Usuario;
                    comando.Parameters.Add("@Clave", System.Data.SqlDbType.VarChar, 255).Value = contraseñaEncriptada;

                    using (SqlDataReader lectura = await comando.ExecuteReaderAsync())
                    {
                        if (lectura.Read())
                        {
                            return new Sesion
                            {
                                IdUsuario = lectura.GetInt32(0),
                                Usuario = lectura.GetString(1),
                                Nombre = lectura.GetString(2),
                                Apellido = lectura.GetString(3),
                                Email = lectura.GetString(4),
                                Cedula = lectura.GetString(5),
                                Telefono = lectura.GetString(6),
                                Genero = lectura.GetString(7),
                                Rol = lectura.GetString(8)
                            };
                        }
                    }
                }
                return null;
            }
        }

        public async Task<bool> VerificarRespuesta(Respuestas respuestas)
        {
            string query = "Select Count(*) From RespuestasSeguridad where Respuesta = @Respuesta1 or Respuesta = @Respuesta2 or Respuesta = @Respuesta3;"; 
            using (SqlConnection conexion = await this.conexion.Conectar())
            {
                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    string respuestaEncriptada1 = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(respuestas.Respuesta1)));
                    string respuestaEncriptada2 = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(respuestas.Respuesta2)));
                    string respuestaEncriptada3 = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(respuestas.Respuesta3)));

                    comando.Parameters.Add("@Respuesta1", System.Data.SqlDbType.VarChar, 255).Value = respuestaEncriptada1;
                    comando.Parameters.Add("@Respuesta2", System.Data.SqlDbType.VarChar, 255).Value = respuestaEncriptada2;
                    comando.Parameters.Add("@Respuesta3", System.Data.SqlDbType.VarChar, 255).Value = respuestaEncriptada3;

                    var resultado = await comando.ExecuteScalarAsync();

                    return Convert.ToInt32(resultado) > 2;
                }
            }
        }

        public async Task<bool> UpdateClave(string clave)
        {
            string query = "UPDATE Usuarios SET Clave = @Clave WHERE IdUsuario = 1;"; 
            using (SqlConnection conexion = await this.conexion.Conectar())
            {
                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    string contraseñaEncriptada = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(clave)));

                    comando.Parameters.Add("@Clave", System.Data.SqlDbType.NVarChar, 250).Value = contraseñaEncriptada;

                    return await comando.ExecuteNonQueryAsync() > 0;
                }
            }
        }

        public async Task<bool> VerificarClave(string clave, int id)
        {
            string query = "Select Count(*) From Usuarios where IdUsuario = @IdUsuario and Clave = @Clave"; 
            using (SqlConnection conexion = await this.conexion.Conectar())
            {
                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    string contraseñaEncriptada = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(clave)));

                    comando.Parameters.Add("@IdUsuario", System.Data.SqlDbType.VarChar, 20).Value = id;
                    comando.Parameters.Add("@Clave", System.Data.SqlDbType.VarChar, 255).Value = contraseñaEncriptada;

                    var resultado = await comando.ExecuteScalarAsync();

                    return Convert.ToInt32(resultado) > 0;
                }
            }
        }

        public async Task<bool> UpdateUser(string user, int id)
        {
            string query = "UPDATE Usuarios SET Usuario = @Usuario WHERE IdUsuario = @IdUsuario;"; 
            using (SqlConnection conexion = await this.conexion.Conectar())
            {
                using (SqlCommand comando = new SqlCommand(query, conexion))
                {

                    comando.Parameters.Add("@IdUsuario", System.Data.SqlDbType.VarChar, 20).Value = id;
                    comando.Parameters.Add("@Usuario", System.Data.SqlDbType.VarChar, 255).Value = user;

                    return await comando.ExecuteNonQueryAsync() > 0;
                }
            }
        }
    }
}
