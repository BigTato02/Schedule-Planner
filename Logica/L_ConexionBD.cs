using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Datos;
using Entidades;
using Microsoft.Data.SqlClient;

namespace Logica
{
    public class L_ConexionBD
    {
        private readonly D_ConexionBD conexion = new D_ConexionBD();

        public async Task<Errores> ProbarConexion()
        {
            Errores errores = new Errores();

            try
            {
                using (var conexion = await this.conexion.Conectar())
                {
                    errores.EstadoError = true;
                    errores.Mensaje = "Conexion establecida con la Base de Datos.";
                }
            }
            catch (Exception ex) 
            {
                errores.EstadoError = false;
                errores.Mensaje = ex.Message;
            }

            return errores;
        }
    }
}
