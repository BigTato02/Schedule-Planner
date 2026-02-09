using Datos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Logica
{
    public class L_Restricciones
    {
        private D_Restricciones _dRestricciones = new D_Restricciones();

        public async Task<bool> VerificarRestriccionDocente(int cedula, int idPeriodo)
        {
            return await _dRestricciones.VerificarRestriccionDocente(cedula, idPeriodo);
        }
    }
}
