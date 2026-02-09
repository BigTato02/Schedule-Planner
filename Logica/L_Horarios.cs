using Datos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Logica
{
    public class L_Horarios
    {
        private D_Horarios _dHorarios = new D_Horarios();

        public async Task<List<Horarios>> ReadHorarios()
        {
            try
            {
                return await _dHorarios.GetHorariosDetallados();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al leer horarios: " + ex.Message);
            }
        }

        public async Task<Errores> InsertarHorariosMasivos(List<Horarios> lista)
        {
            Errores errores = new Errores();
            try
            {
                bool resultado = await _dHorarios.InsertarHorariosMasivos(lista);
                errores.EstadoError = resultado;
                errores.Mensaje = resultado ? "Horarios guardados correctamente." : "No se pudieron guardar los horarios.";
            }
            catch (Exception ex)
            {
                errores.EstadoError = false;
                errores.Mensaje = "Error al guardar horarios: " + ex.Message;
            }
            return errores;
        }
        
        public async Task<(bool Exito, int IdGenerado, string Mensaje)> InsertarHorarioManual(Horarios horario)
        {
             try
             {
                 int id = await _dHorarios.InsertarHorarioIndividual(horario);
                 if (id > 0) return (true, id, "Guardado correctamente");
                 else return (false, 0, "No se guardó el registro.");
             }
             catch (Exception ex)
             {
                 return (false, 0, ex.Message);
             }
        }
        public async Task<bool> EliminarHorario(int idHorario)
        {
            return await _dHorarios.EliminarHorario(idHorario);
        }

        public async Task<bool> VerificarCruceDocente(int cedula, int idPeriodo)
        {
            return await _dHorarios.VerificarCruceDocente(cedula, idPeriodo);
        }
    }
}
