using Entidades;
using Logica;
using Microsoft.Identity.Client.Platforms.Features.DesktopOs.Kerberos;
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
using System.Security.Cryptography;


namespace Presentacion.Views
{
    public partial class ModificarClave : UserControl
    {
        #region Atributos
        private bool visible = true;
        private bool oculto = false;
        #endregion

        #region Instancias
        private readonly L_Usuarios lUsuarios = new L_Usuarios();
        private Errores errores = new Errores();
        #endregion
        public ModificarClave()
        {
            InitializeComponent();
        }

        //Botones

        #region Boton para confirmar clave actual
        private async void BtnConfirmarClaveActual_Click(object sender, EventArgs e)
        {

            //Validar campos vacios
            
            if (!ValidarCampos())
                return;

            //Logica y Datos

            LabelStateUtil.SetStatus(LblEstado, "Validando contraseña...", Color.Black);
            LabelStateUtil.SetVisibilidad(LblEstado, visible);
            BtnConfirmarClaveActual.Enabled = false;

            //Delay Real

            errores = await lUsuarios.VerificarClave(TxtClaveActual.Text, Sesion.Actual.IdUsuario);
            await Task.Delay(100);

            if (errores.EstadoError)
            {
                LabelStateUtil.SetStatus(LblEstado, "Contraseña correcta", Color.Green);
                await Task.Delay(1000);
                LabelStateUtil.SetVisibilidad(LblEstado, oculto);
                BtnConfirmarClaveActual.Enabled = false;
                //Ocultar controles
                LblClaveActual.Visible = oculto;
                TxtClaveActual.Visible = oculto;
                BtnConfirmarClaveActual.Visible = oculto;
                ChkMostrarClave.Visible = oculto;
                //Visibilisar controles
                LblClaveNueva.Visible = visible;
                TxtClaveNueva.Clear();
                TxtClaveNueva.Visible = visible;
                ChkMostrarClaveNueva.Visible = visible;
                TxtRepetirClaveNueva.Clear();
                TxtRepetirClaveNueva.Visible = visible;
                ChkRepetirClave.Visible = visible;

                BtnConfirmarClaveNueva.Visible = visible;
            }

            else if (errores.Mensaje.Contains("incorrecta"))
            {
                LabelStateUtil.SetStatus(LblEstado, "Contraseña incorrecta", Color.Red);
                LabelStateUtil.SetVisibilidad(LblEstado, visible);
                BtnConfirmarClaveActual.Enabled = true;
            }

            else
            {
                MessageBox.Show($"{errores.Mensaje}", "Validación de credenciales", MessageBoxButtons.OK, MessageBoxIcon.Error);
                BtnConfirmarClaveActual.Enabled = true;
            }
        }

        #endregion

        #region Boton para confirmar la clave nueva

        //Validar campos vacios
        private async void BtnConfirmarClaveNueva_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            //Logica y Datos
            LabelStateUtil.SetStatus(LblEstado, "Validando contraseña...", Color.Black);
            LabelStateUtil.SetVisibilidad(LblEstado, visible);
            BtnConfirmarClaveNueva.Enabled = false;

            if (TxtClaveNueva.Text != TxtRepetirClaveNueva.Text)
            {
                LabelStateUtil.SetStatus(LblEstado, "Las contraseñas deben coincidir", Color.Red);
                LabelStateUtil.SetVisibilidad(LblEstado, visible);
                BtnConfirmarClaveNueva.Enabled = true;
                return;
            }

            //Delay Real

            errores = await lUsuarios.UpdateClave(TxtClaveNueva.Text);
            await Task.Delay(100);

            if (errores.EstadoError)
            {
                LabelStateUtil.SetStatus(LblEstado, "Contraseña actualizada exitosamente", Color.Green);
                await Task.Delay(1000);
                LabelStateUtil.SetVisibilidad(LblEstado, oculto);
                this.FindForm()!.Close();
            }

            else
            {
                MessageBox.Show($"{errores.Mensaje}", "Validación de credenciales", MessageBoxButtons.OK, MessageBoxIcon.Error);
                BtnConfirmarClaveNueva.Enabled = true;
            }
        }
        #endregion


        #region Boton de volver
        private void BtnVolver_Click(object sender, EventArgs e)
        {
            Form form = this.FindForm()!;
            form?.Close();
        }

        #endregion

        //Eventos

        #region Checked Changed
        private void ChkMostrarClave_CheckedChanged(object sender, EventArgs e)
        {
            if (ChkMostrarClave.Checked)
            {
                TxtClaveActual.UseSystemPasswordChar = false; // Mostrar
            }
            else
            {
                TxtClaveActual.UseSystemPasswordChar = true;  // Ocultar
            }
        }

        private void ChkMostrarClaveNueva_CheckedChanged(object sender, EventArgs e)
        {
            if (ChkMostrarClaveNueva.Checked)
            {
                TxtClaveNueva.UseSystemPasswordChar = false; // Mostrar
            }
            else
            {
                TxtClaveNueva.UseSystemPasswordChar = true;  // Ocultar
            }
        }

        private void ChkRepetirClave_CheckedChanged(object sender, EventArgs e)
        {
            if (ChkRepetirClave.Checked)
            {
                TxtRepetirClaveNueva.UseSystemPasswordChar = false; // Mostrar
            }
            else
            {
                TxtRepetirClaveNueva.UseSystemPasswordChar = true;  // Ocultar
            }
        }
        #endregion

        #region MouseDown
        private void PnlSuperior_MouseDown(object sender, MouseEventArgs e)
        {
            Form form = this.FindForm()!;
            MoverFormulario.ReleaseCapture();
            MoverFormulario.SendMessage(form.Handle, MoverFormulario.WM_NCLBUTTONDOWN, (IntPtr)MoverFormulario.HT_CAPTION, IntPtr.Zero);
        }

        #endregion

        //Validacion de Campos Vacios

        #region Error Provider
        private bool ValidarCampos()
        {
            Dictionary<Control, string> campos = new Dictionary<Control, string>
            {
                { TxtClaveActual, "Contraseña actual"},
                { TxtClaveNueva, "Contraseña nueva"},
                { TxtRepetirClaveNueva, "Repetir contraseña"},
            };

            return CamposVacios.Start(campos, ErrValidar);
        }

        #endregion
    }

}
