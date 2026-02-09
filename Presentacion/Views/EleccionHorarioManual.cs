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
    public partial class EleccionHorarioManual : UserControl
    {
        public EleccionHorarioManual()
        {
            InitializeComponent();
        }

        #region Click
        private void BtnAsignaturas_Click(object sender, EventArgs e)
        {
            Form form = this.FindForm()!;
            form.DialogResult = DialogResult.Yes;
            form.Close();
        }

        private void BtnDocentes_Click(object sender, EventArgs e)
        {
            Form form = this.FindForm()!;
            form.DialogResult = DialogResult.No;
            form.Close();
        }

        private void BtnVolver_Click(object sender, EventArgs e)
        {
            Form form = this.FindForm()!;
            form.Close();
        }
        #endregion
    }
}
