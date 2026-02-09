using Presentacion.Funciones;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presentacion.Views
{
    public partial class CierreDeSesion : UserControl
    {
        public CierreDeSesion()
        {
            InitializeComponent();
        }

        //Eventos

        #region MouseDown
        private void PnlSuperior_MouseDown(object sender, MouseEventArgs e)
        {
            Form form = this.FindForm()!;
            MoverFormulario.ReleaseCapture();
            MoverFormulario.SendMessage(form.Handle, MoverFormulario.WM_NCLBUTTONDOWN, (IntPtr)MoverFormulario.HT_CAPTION, IntPtr.Zero);

        }

        #endregion

        #region Click 
        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            Form form = this.FindForm()!;
            form.Close();
        }

        private void BtnAceptar_Click(object sender, EventArgs e)
        {
            Form form = this.FindForm()!;
            form.DialogResult = DialogResult.OK;
            form.Close();
        }
        #endregion
    }
}
