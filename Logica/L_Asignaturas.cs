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
    public class L_Asignaturas
    {
        private readonly D_Asignaturas DAsignaturas = new D_Asignaturas();

        public async Task<Errores> AgregarAsignatura(Asignaturas asignaturas)
        {
            Errores errores = new Errores();

            try
            {
                int filas = await DAsignaturas.AgregarAsignatura(asignaturas);

                if (filas == 0)
                    throw new Exception("No se pudo agregar la asignatura");

                errores.EstadoError = true;
                errores.Mensaje = "La asignatura ha sido agregada";
            }
            catch (DuplicateNameException)
            {
                errores.EstadoError = false;
                errores.Mensaje = "Nombre de asignatura ya registrado";
            }
            catch (Exception ex)
            {
                errores.EstadoError = false;
                errores.Mensaje = ex.Message;
            }
            return errores;
        }

        public async Task<List<Asignaturas>> ReadAsignaturas()
        {
            try
            {
                var resultado = await DAsignaturas.ReadAsignaturas();

                Errores.Actual.EstadoError = true;
                return resultado;
            }
            catch (Exception ex)
            {
                Errores.Actual.EstadoError = false;
                Errores.Actual.Mensaje = "Error: " + ex.Message;
                return null!;
            }
        }

        public async Task<List<Asignaciones>> ReadAsignaciones()
        {
            try
            {
                var resultado = await DAsignaturas.ReadAsignaciones();

                Errores.Actual.EstadoError = true;
                return resultado;
            }
            catch (Exception ex)
            {
                Errores.Actual.EstadoError = false;
                Errores.Actual.Mensaje = "Error: " + ex.Message;
                return null!;
            }
        }

        public async Task<Errores> DeleteAsignacion(string nombre, string seccion)
        {
            Errores errores = new Errores();

            try
            {
                bool existe = await DAsignaturas.DeleteAsignacion(nombre, seccion);

                errores.EstadoError = existe;
                errores.Mensaje = existe ? "Asignatura eliminada exisitosamente" : "Ocurrió un error eliminando la asignatura";
            }
            catch (Exception ex)
            {
                errores.EstadoError = false;
                errores.Mensaje = ex.Message;
            }
            return errores;
        }

        public async Task<Errores> AsignarMateria(string nombreasignatura, int cedula, string seccion, int? idUsuario)
        {
            Errores errores = new Errores();

            try
            {
                var todas = await DAsignaturas.ReadAsignaciones();
                var existente = todas.FirstOrDefault(a => 
                    a.NombreAsignatura.Equals(nombreasignatura, StringComparison.OrdinalIgnoreCase) && 
                    a.Seccion.Equals(seccion, StringComparison.OrdinalIgnoreCase)
                );

                if (existente != null)
                {
                    
                    if (existente.CedulaAsignada == 0)
                    {
                        
                        Asignaturas asigUpdate = new Asignaturas 
                        { 
                            CedulaAsignada = cedula, 
                            NombreAsignatura = nombreasignatura, 
                            Seccion = seccion,
                            IdUsuario = idUsuario 
                        };
                        bool actualizado = await DAsignaturas.UpdateAsignacion(asigUpdate);
                        
                        errores.EstadoError = actualizado;
                        errores.Mensaje = actualizado ? "Materia asignada al docente correctamente (Actualizada)." : "Error al actualizar asignación.";
                        return errores;
                    }
                    else
                    {
                        
                        errores.EstadoError = false;
                        errores.Mensaje = $"La materia '{nombreasignatura}' ya está asignada al docente {existente.Nombre} {existente.Apellido}.\nUse 'Editar' si desea cambiarlo.";
                        return errores;
                    }
                }

                
                bool existe = await DAsignaturas.AsignarMateria(nombreasignatura, cedula, seccion, idUsuario);

                errores.EstadoError = existe;
                errores.Mensaje = existe ? "Materia asignada exitosamente" : "Ocurrió un error al asignar la materia";
            }
            catch (Exception ex)
            {
                errores.EstadoError = false;
                errores.Mensaje = ex.Message;
            }
            return errores;
        }

        public async Task<Errores> UpdateAsignacion(Asignaturas asignatura)
        {
            Errores errores = new Errores();

            try
            {
                bool existe = await DAsignaturas.UpdateAsignacion(asignatura);

                errores.EstadoError = existe;
                errores.Mensaje = existe ? "Materia asignada exitosamente" : "Ocurrió un error al asignar la materia";
            }
            catch (Exception ex)
            {
                errores.EstadoError = false;
                errores.Mensaje = ex.Message;
            }
            return errores;
        }

        public async Task<int> GarantizarAsignacion(string nombreAsignatura, string seccion, int? idUsuario)
        {
            var todas = await DAsignaturas.ReadAsignaciones();
            var existente = todas.FirstOrDefault(a => 
                a.NombreAsignatura.Equals(nombreAsignatura, StringComparison.OrdinalIgnoreCase) && 
                a.Seccion.Equals(seccion, StringComparison.OrdinalIgnoreCase)
            );

            if (existente != null)
            {
                return existente.IdAsignacion;
            }

            return await DAsignaturas.CrearAsignacionSinDocente(nombreAsignatura, seccion, idUsuario);
        }
    }
}
