using System;
using System.Collections.Generic;
using Datos;
using Entidades;

namespace Logica
{
    public class L_Disponibilidad
    {
        private readonly D_Disponibilidad _dDisponibilidad = new D_Disponibilidad();

        public List<DisponibilidadDocente> GetDisponibilidadPorDocente(int cedula)
        {
            try 
            {
                return _dDisponibilidad.GetDisponibilidadPorDocente(cedula);
            }
            catch (Exception)
            {
                throw; 
            }
        }

        public void InsertarDisponibilidad(DisponibilidadDocente disp)
        {
            if (disp.CedulaDocente <= 0) throw new ArgumentException("Cédula inválida");
            _dDisponibilidad.InsertarDisponibilidad(disp);
        }

        public void EliminarPorDocente(int cedula)
        {
            _dDisponibilidad.EliminarPorDocente(cedula);
        }

        public async System.Threading.Tasks.Task<bool> VerificarDisponibilidad(int cedula, int idPeriodo)
        {
            return await _dDisponibilidad.VerificarDisponibilidad(cedula, idPeriodo);
        }
    }
}
