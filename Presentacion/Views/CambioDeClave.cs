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
    public partial class CambioDeClave : Form
    {
        public CambioDeClave()
        {
            InitializeComponent();
        }

        #region Metodo de Abrir Formulario
        private void AbrirFormulario(UserControl formulario)
        {
            PnlContenedor.Controls.Clear();

            formulario.Dock = DockStyle.Fill;

            PnlContenedor.Controls.Add(formulario);
        }
        #endregion

        #region Abrir Formulario
        private void CambioDeClave_Load(object sender, EventArgs e)
        {
            AbrirFormulario(new ModificarClave());
        }
        #endregion
    }
}
