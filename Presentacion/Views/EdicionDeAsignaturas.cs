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
    public partial class EdicionDeAsignaturas : Form
    {
        #region Atributos
        public string nombre = string.Empty;
        public int semestre = 0;
        public string seccion = string.Empty;
        public string asignatura = string.Empty;
        #endregion

        public EdicionDeAsignaturas()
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
        private void EdicionDeAsignaturas_Load(object sender, EventArgs e)
        {
            AbrirFormulario(new EditarAsignaturas()
            {
                NombreActual = nombre,
                Semestre = semestre,
                Seccion = seccion,
                Asignatura = asignatura
            });
        }

        #endregion
    }
}
