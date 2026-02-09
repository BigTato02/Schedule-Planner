using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentacion.Utilidades
{
    internal static class LabelStateUtil
    {
        internal static void SetStatus(Label lbl, string mensaje, Color color)
        {
            lbl.Text = mensaje;
            lbl.ForeColor = color;
        }
        internal static void SetVisibilidad(Label lbl, bool estado)
        {
            lbl.Visible = estado;
        }
    }
}
