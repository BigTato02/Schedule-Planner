using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentacion.Validaciones
{
    internal static class CondicionesDeCampos
    {
        internal static void ValidacionPassword(object sender, CancelEventArgs e, TextBox clave, ErrorProvider error)
        {
            if (!string.IsNullOrWhiteSpace(clave.Text) && clave.TextLength <8)
            {
                error.SetError(clave, "Mínimo 8 caracteres");
                e.Cancel = true;    
            }
            else
            {
                error.SetError(clave, string.Empty);
            }
        }
    }
}
