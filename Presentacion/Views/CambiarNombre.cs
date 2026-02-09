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
    public partial class CambiarNombre : Form
    {
        public CambiarNombre()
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
        private void CambiarNombre_Load(object sender, EventArgs e)
        {
            AbrirFormulario(new ModificarUsuario());
         }
        #endregion

    }
}
