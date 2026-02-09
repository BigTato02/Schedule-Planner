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
    public partial class EdicionDeDocentes : Form
    {
        #region Atributos
        public int cedula = 0;
        public string nombre = string.Empty;
        public string apellido = string.Empty;
        #endregion

        public EdicionDeDocentes()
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

        private void EdicionDeDocentes_Load(object sender, EventArgs e)
        {
            AbrirFormulario(new EditarDocentes()
            {
                Nombre = nombre,
                Apellido = apellido,
                CedulaActual = cedula,
            });
        }

        #endregion
    }
}
