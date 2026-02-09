using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace Datos
{
    public class D_ConexionBD
    {   
        public string cadenaConexion { get; } =
            $"Data Source = {Get("Horarios_HOST")};"
            + $" Initial Catalog = {Get("Horarios_NAME")};"
            + $"User Id= {Get("Horarios_USER")};"
            + $"Password= {Get("Horarios_PASS")};"
            + "TrustServerCertificate = True;";

        private static string Get(string name) =>
            Environment.GetEnvironmentVariable(name)
            ?? throw new Exception($"No se encuentra configurado el: {name}. Contacta con el admin de sistemas.");

        public async Task<SqlConnection> Conectar()
        {
            SqlConnection conexion = new SqlConnection(cadenaConexion);
            await conexion.OpenAsync();
            return conexion;
        }
    }
}
