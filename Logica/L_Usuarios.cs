using Datos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;

namespace Logica
{
    public class L_Usuarios
    {
        private readonly D_Usuarios DUsuarios = new D_Usuarios();

        public async Task<Errores> IniciarSesion(Usuarios usuario)
        {
            Errores errores = new Errores();

            try
            {

                var resultado = await DUsuarios.IniciarSesion(usuario);

                if (resultado == null)
                {
                    errores.EstadoError = false;
                    errores.Mensaje = "Credenciales incorrectas";
                }
                else
                {
                    Sesion.Actual = resultado;
                    errores.EstadoError = true;
                    errores.Mensaje = $"Bienvenido {usuario.Usuario}";
                }

            }
            catch (Exception ex)
            {
                errores.EstadoError = false;
                errores.Mensaje = ex.Message;
            }

            return errores;
        }
        public async Task<Errores> VerificarRespuesta(Respuestas respuestas)
        {
            Errores errores = new Errores();

            try
            {

                bool existe = await DUsuarios.VerificarRespuesta(respuestas);

                errores.EstadoError = existe;
                errores.Mensaje = existe ? $"Respuestas de seguridad verificadas correctamente" : "Ha ingresado incorrectamente una o mas respuestas";
            }
            catch (Exception ex)
            {
                errores.EstadoError = false;
                errores.Mensaje = ex.Message;
            }

            return errores;
        }
        public async Task<Errores> UpdateClave(string clave)
        {
            Errores errores = new Errores();

            try
            {

                bool existe = await DUsuarios.UpdateClave(clave);

                errores.EstadoError = existe;
                errores.Mensaje = existe ? "Contraseña actualizada exisitosamente" : "Ocurrió un error actualizando la contraseña";
            }
            catch (Exception ex)
            {
                errores.EstadoError = false;
                errores.Mensaje = ex.Message;
            }
            return errores;
        }
        public async Task<Errores> VerificarClave(string clave, int id)
        {
            Errores errores = new Errores();
            try
            {
                bool existe = await DUsuarios.VerificarClave(clave, id);

                errores.EstadoError = existe;
                errores.Mensaje = existe ? $"Contraseña ingresada correctamente" : "Ha ingresado la contraseña incorrectamente";
            }
            catch (Exception ex)
            {
                errores.EstadoError = false;
                errores.Mensaje = ex.Message;
            }
            return errores;
        }
        public async Task<Errores> UpdateUser(string user, int id)
        {
            Errores errores = new Errores();

            try
            {
                bool existe = await DUsuarios.UpdateUser(user, id);

                errores.EstadoError = existe;
                errores.Mensaje = existe ? "Usuario actualizado exisitosamente" : "Ocurrió un error actualizando el usuario";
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
