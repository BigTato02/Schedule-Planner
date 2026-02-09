using Entidades;
using Logica;
using Presentacion.Funciones;
using Presentacion.Utilidades;
using Presentacion.Validaciones;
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
    public partial class AgregarDocentes : UserControl
    {
        #region Atributos
        private bool visible = true;
        private bool oculto = false;
        private bool agregado = false;
        #endregion

        #region Instancias
        L_Docentes lDocentes = new L_Docentes();
        Errores errores = new Errores();
        #endregion

        public AgregarDocentes()
        {
            InitializeComponent();
        }

        #region KeyPress
        private void TxtCedula_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
        #endregion

        //Evento 

        #region Click
        private async void BtnAgregarDocente_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            LabelStateUtil.SetStatus(LblEstado, "Agregando docente...", Color.Black);
            LabelStateUtil.SetVisibilidad(LblEstado, visible);
            BtnAgregarDocente.Enabled = false;

            Docentes docente = new Docentes()
            {
                Nombre = TxtNombre.Text,
                Apellido = TxtApellido.Text,
                Cedula = Convert.ToInt32(TxtCedula.Text)
            };

            errores = await lDocentes.AgregarDocente(docente);

            if (errores.EstadoError)
            {
                LabelStateUtil.SetStatus(LblEstado, errores.Mensaje, Color.Green);
                agregado = true;
                await Task.Delay(1500);
                LabelStateUtil.SetVisibilidad(LblEstado, oculto);
                TxtNombre.Clear();
                TxtApellido.Clear();
                TxtCedula.Clear();
                BtnAgregarDocente.Enabled = true;
            }
            else if (errores.Mensaje.Contains("registrado"))
            {
                LabelStateUtil.SetStatus(LblEstado, errores.Mensaje, Color.Red);
                BtnAgregarDocente.Enabled = true;
            }
            else
            {
                MessageBox.Show($"{errores.Mensaje}", "Agregar Docente", MessageBoxButtons.OK, MessageBoxIcon.Error);
                BtnAgregarDocente.Enabled = true;
            }
        }
        #endregion

        //Error 

        #region Error Provider
        private bool ValidarCampos()
        {
            Dictionary<Control, string> campos = new Dictionary<Control, string>
            {
                { TxtNombre, "Nombre"},
                { TxtApellido, "Apellido"},
            { TxtCedula, "Cédula"}
            };
            return CamposVacios.Start(campos, ErrValidar);
        }
        #endregion

        //Boton

        #region Boton para volver

        private void BtnVolver_Click(object sender, EventArgs e)
        {
            Form form = this.FindForm()!;
            if (agregado)
            {
                form.DialogResult = DialogResult.OK;
            }
            form?.Close();
        }

        #endregion

        //Arrastrar Formulario

        #region Arrastrar Formulario

        private void PnlSuperior_MouseDown(object sender, MouseEventArgs e)
        {
            Form form = this.FindForm()!;
            MoverFormulario.ReleaseCapture();
            MoverFormulario.SendMessage(form.Handle, MoverFormulario.WM_NCLBUTTONDOWN, (IntPtr)MoverFormulario.HT_CAPTION, IntPtr.Zero);
        }

        #endregion

        private void LblCedula_Click(object sender, EventArgs e)
        {

        }
    }
}
