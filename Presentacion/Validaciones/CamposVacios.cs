using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentacion.Validaciones
{
    internal static class CamposVacios
    {
        internal static bool Start(Dictionary<Control, string> campos, ErrorProvider error)
        {
            bool esValido = true;
            error.Clear();

            foreach (var recorrer in campos)
            {
                var txt = recorrer.Key;
                var nombreCampo = recorrer.Value;

                if (string.IsNullOrWhiteSpace(txt.Text))
                {
                    error.SetError(txt, $"{nombreCampo} es obligatorio");
                    esValido = false;
                }

            }

            if (!esValido)
            {
                campos.Keys.FirstOrDefault(r => !string.IsNullOrWhiteSpace(error.GetError(r)))?.Focus();
            }

            return esValido;
           
        }
    }

}
