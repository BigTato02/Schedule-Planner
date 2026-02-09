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
    public partial class RecuperarClaves : Form
    {
        #region Atributos
        private bool visible = true;
        #endregion

        #region Instancias
        private readonly L_Usuarios lUsuarios = new L_Usuarios();
        private Errores errores = new Errores();
        #endregion

        public RecuperarClaves()
        {
            InitializeComponent();
        }

        //Botones

        #region Volver
        private void BtnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        #endregion

        #region Cerrar
        private void BtnCerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        #endregion

        #region Confirmar
        private async void KbtnConfirmar_Click(object sender, EventArgs e)
        {
            if (!ValidarCamposVacios())
                return;

            LabelStateUtil.SetStatus(LblEstado, "Validando respuestas...", Color.Black);
            LabelStateUtil.SetVisibilidad(LblEstado, visible);
            KbtnConfirmar.Enabled = false;

            Respuestas credencial = new Respuestas()
            {
                Respuesta1 = TxtRespuesta1.Text,
                Respuesta2 = TxtRespuesta2.Text,
                Respuesta3 = TxtRespuesta3.Text
            };

            errores = await lUsuarios.VerificarRespuesta(credencial);
            if (errores.EstadoError)
            {
                this.Hide();
                CambiarClave cambiar = new CambiarClave();
                cambiar.ShowDialog();
                this.Close();
            }
            else if(errores.Mensaje.Contains("incorrectamente"))
            {
                LabelStateUtil.SetStatus(LblEstado, "Ha ingresado incorrectamente una o mas respuestas.", Color.Red);
                LabelStateUtil.SetVisibilidad(LblEstado, visible);
                KbtnConfirmar.Enabled = true;
            }
            else
            {
                MessageBox.Show($"{errores.Mensaje}", "Validación de respuestas", MessageBoxButtons.OK, MessageBoxIcon.Error);
                KbtnConfirmar.Enabled = true;
            }
        }
        #endregion

        //Metodos

        #region Metodos internos
        private bool ValidarCamposVacios()
        {
            Dictionary<Control, string> campos = new Dictionary<Control, string>()
            {
                {TxtRespuesta1, "Respuesta 1" },
                {TxtRespuesta2, "Respuesta 2" },
                {TxtRespuesta3, "Respuesta 3" },
            };
            return CamposVacios.Start(campos, ErrRecuperarClave);
        }
        #endregion

        //Eventos

        #region MouseDown
        private void PnlPrincipal_MouseDown(object sender, MouseEventArgs e)
        {
            MoverFormulario.ReleaseCapture();
            MoverFormulario.SendMessage(this.Handle, MoverFormulario.WM_NCLBUTTONDOWN, (IntPtr)MoverFormulario.HT_CAPTION, IntPtr.Zero);
        }

        private void PicNombreyLogo_MouseDown(object sender, MouseEventArgs e)
        {
            MoverFormulario.ReleaseCapture();
            MoverFormulario.SendMessage(this.Handle, MoverFormulario.WM_NCLBUTTONDOWN, (IntPtr)MoverFormulario.HT_CAPTION, IntPtr.Zero);
        }
        #endregion

        #region CheckedChanged
        private void ChkMostrarClave_CheckedChanged(object sender, EventArgs e)
        {
            if (ChkMostrarClave.Checked)
            {
                TxtRespuesta1.UseSystemPasswordChar = false; // Mostrar
                TxtRespuesta2.UseSystemPasswordChar = false; // Mostrar
                TxtRespuesta3.UseSystemPasswordChar = false; // Mostrar

            }
            else
            {
                TxtRespuesta1.UseSystemPasswordChar = true;  // Ocultar
                TxtRespuesta2.UseSystemPasswordChar = true;  // Ocultar
                TxtRespuesta3.UseSystemPasswordChar = true;  // Ocultar
            }
        }
        #endregion
    }
}
