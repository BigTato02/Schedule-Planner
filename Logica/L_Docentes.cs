using Datos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logica
{
    public class L_Docentes
    {
        private readonly D_Docentes DDocentes = new D_Docentes();

        public async Task<Errores> AgregarDocente(Docentes docente)
        {
            Errores errores = new Errores();

            try
            {
                int filas = await DDocentes.AgregarDocente(docente);

                if (filas == 0)
                    throw new Exception("No se pudo agregar el docente");

                errores.EstadoError = true;
                errores.Mensaje = "El docente ha sido agregado";
            }
            catch (DuplicateNameException)
            {
                errores.EstadoError = false;
                errores.Mensaje = "Número de cédula de identidad ya registrado";
            }
            catch (Exception ex)
            {
                errores.EstadoError = false;
                errores.Mensaje = ex.Message;
            }
            return errores;
        }

        public async Task<Errores> UpdateDocente(Docentes docentes)
        {
            Errores errores = new Errores();

            try
            {

                bool existe = await DDocentes.UpdateDocente(docentes);

                errores.EstadoError = existe;
                errores.Mensaje = existe ? "Datos de docente actualizados exisitosamente" : "Ocurrió un error actualizando los datos del docente";
            }
            catch (DuplicateNameException)
            {
                errores.EstadoError = false;
                errores.Mensaje = "Número de cédula de identidad ya registrado";
            }
            catch (Exception ex)
            {
                errores.EstadoError = false;
                errores.Mensaje = ex.Message;
            }
            return errores;
        }

        public async Task<List<Docentes>> ReadDocentes()
        {
            try
            {
                var resultado = await DDocentes.ReadDocentes();

                Errores.Actual.EstadoError = true;
                Errores.Actual.Mensaje = "No se han encontrado docentes registrados en la base de datos. " +
                                         "Por favor registre al menos un docente";
                return resultado;
            }
            catch (Exception ex)
            {
                Errores.Actual.EstadoError = false;
                Errores.Actual.Mensaje = "Error: " + ex.Message;
                return null!;
            }
        }

        public async Task<Errores> DeleteDocente(int cedula)
        {
            Errores errores = new Errores();

            try
            {
                bool existe = await DDocentes.DeleteDocente(cedula);

                errores.EstadoError = existe;
                errores.Mensaje = existe ? "Docente eliminado exisitosamente" : "Ocurrió un error eliminando al docente";
            }
            catch (Exception ex)
            {
                errores.EstadoError = false;
                errores.Mensaje = ex.Message + "prueba";
            }
            return errores;
        }
    }
}