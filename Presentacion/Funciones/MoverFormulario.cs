using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices;

namespace Presentacion.Funciones
{
    internal static class MoverFormulario
    {
        static internal readonly int WM_NCLBUTTONDOWN = 0xA1;
        static internal readonly int HT_CAPTION = 0x2;

        [DllImport("user32.dll")]
        internal static extern int SendMessage(IntPtr hWnd, int wMsg, IntPtr wParam, IntPtr Iparam);
        [DllImport("user32.dll")]
        internal static extern bool ReleaseCapture();
    }
}
