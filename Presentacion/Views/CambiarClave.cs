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
    public partial class CambiarClave : Form
    {
        #region Atributos
        private bool visible = true;
        private bool oculto = false;
        #endregion

        #region Instancias
        L_Usuarios lUsuarios = new L_Usuarios();
        Errores errores = new Errores();
        #endregion

        public CambiarClave()
        {
            InitializeComponent();
        }

        //Metodos

        #region Metodos Internos
        private bool ValidarCamposVacios()
        {
            Dictionary<Control, string> campos = new Dictionary<Control, string>()
            {
                {TxtClaveNueva, "Clave" },
                {TxtRepetirClaveNueva, "Clave" }
            };
            return CamposVacios.Start(campos, ErrCambiarClave);
        }
        #endregion

        //Botones

        #region Confirmar
        private async void KbtnConfirmar_Click(object sender, EventArgs e)
        {
            if (!ValidarCamposVacios())
                return;

            if (TxtClaveNueva.Text != TxtRepetirClaveNueva.Text)
            {
                LabelStateUtil.SetStatus(LblEstado, "Las contraseñas deben coincidir", Color.Red);
                LabelStateUtil.SetVisibilidad(LblEstado, visible);
                KbtnConfirmar.Enabled = true;
                return;
            }

            string clave = TxtClaveNueva.Text;

            errores = await lUsuarios.UpdateClave(clave);
            if (errores.EstadoError)
            {
                LabelStateUtil.SetStatus(LblEstado, "Contraseña actualizada exitosamente", Color.Green);
                await Task.Delay(1000);
                LabelStateUtil.SetVisibilidad(LblEstado, oculto);

                this.Close();
            }
            else
            {
                MessageBox.Show($"{errores.Mensaje}", "Confirmación", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region CerrarVentana
        private void BtnCerrarVentana_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        #endregion

        #region Volver
        private void BtnParaVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        #endregion

        #region Alternar Visibilidad de Clave
        private void PicMostrarClaveNueva_Click(object sender, EventArgs e)
        {
            AlternarVisibilidadClave.Start(PicMostrarClaveNueva, PicOcultarClaveNueva, TxtClaveNueva);
        }

        private void PicOcultarClaveNueva_Click(object sender, EventArgs e)
        {
            AlternarVisibilidadClave.Start(PicMostrarClaveNueva, PicOcultarClaveNueva, TxtClaveNueva);
        }

        private void PicMostrarClaveNueva2_Click(object sender, EventArgs e)
        {
            AlternarVisibilidadClave.Start(PicMostrarClaveNueva2, PicOcultarClaveNueva2, TxtRepetirClaveNueva);
        }

        private void PicOcultarClaveNueva2_Click(object sender, EventArgs e)
        {
            AlternarVisibilidadClave.Start(PicMostrarClaveNueva2, PicOcultarClaveNueva2, TxtRepetirClaveNueva);
        }
        #endregion

        //Eventos

        #region MouseDown
        private void CambiarClave_MouseDown(object sender, MouseEventArgs e)
        {
            MoverFormulario.ReleaseCapture();
            MoverFormulario.SendMessage(this.Handle, MoverFormulario.WM_NCLBUTTONDOWN, (IntPtr)MoverFormulario.HT_CAPTION, IntPtr.Zero);
        }

        private void PicBordeAzul_MouseDown(object sender, MouseEventArgs e)
        {
            MoverFormulario.ReleaseCapture();
            MoverFormulario.SendMessage(this.Handle, MoverFormulario.WM_NCLBUTTONDOWN, (IntPtr)MoverFormulario.HT_CAPTION, IntPtr.Zero);
        }
        #endregion
    }
}
