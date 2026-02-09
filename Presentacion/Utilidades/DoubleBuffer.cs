using System;
using System.Reflection;
using System.Windows.Forms;
namespace Presentacion.Funciones
{
    internal static class DoubleBuffer
    {
        #region Optimización de Renderizado
        
        
        
        
        
        public static void HabilitarOptimizado(Control control, bool incluirHijos = true)
        {
            if (SystemInformation.TerminalServerSession) return;
            PropertyInfo pi = typeof(Control).GetProperty("DoubleBuffered",
                BindingFlags.Instance | BindingFlags.NonPublic);
            MethodInfo mi = typeof(Control).GetMethod("SetStyle",
                BindingFlags.Instance | BindingFlags.NonPublic);
            if (pi != null && mi != null)
            {
                pi.SetValue(control, true, null);
                ControlStyles estilos = ControlStyles.OptimizedDoubleBuffer |
                                        ControlStyles.AllPaintingInWmPaint;
                mi.Invoke(control, new object[] { estilos, true });
            }
            if (incluirHijos && control.Controls.Count > 0)
            {
                foreach (Control hijo in control.Controls)
                {
                    HabilitarOptimizado(hijo, true);
                }
            }
        }
        #endregion
    }
}