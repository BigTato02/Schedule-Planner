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

namespace Presentacion.Views
{
    public partial class ModificarUsuario : UserControl
    {
        #region Atributos
        private bool visible = true;
        private bool oculto = false;
        #endregion

        #region Instancias
        private readonly L_Usuarios lUsuarios = new L_Usuarios();
        private Errores errores = new Errores();
        #endregion

        public ModificarUsuario()
        {
            InitializeComponent();
        }

        //Eventos

        #region CheckedChanged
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
        #endregion

        #region Click
        private async void BtnConfirmar_Click(object sender, EventArgs e)
        {

            if (!ValidarCampos())
                return;

            //Logica y Datos

            LabelStateUtil.SetStatus(LblEstado, "Validando contraseña...", Color.Black);
            LabelStateUtil.SetVisibilidad(LblEstado, visible);
            BtnConfirmar.Enabled = false;

            //Delay Real

            errores = await lUsuarios.VerificarClave(TxtClaveActual.Text, Sesion.Actual.IdUsuario);
            await Task.Delay(100);

            if (errores.EstadoError)
            {
                LabelStateUtil.SetStatus(LblEstado, "Contraseña validada", Color.Green);
                await Task.Delay(1000);
                LabelStateUtil.SetVisibilidad(LblEstado, oculto);
                BtnConfirmar.Enabled = true;
                //Ocultar controles
                LblClaveActual.Visible = oculto;
                TxtClaveActual.Visible = oculto;
                BtnConfirmar.Visible = oculto;
                ChkMostrarClave.Visible = oculto;
                //Visibilisar controles
                LblNuevoUsuario.Visible = visible;
                TxtNuevoUsuario.Clear();
                TxtNuevoUsuario.Visible = visible;
                BtnConfirmarUsuario.Visible = visible;
            }

            else if (errores.Mensaje.Contains("incorrecta"))
            {
                LabelStateUtil.SetStatus(LblEstado, "Contraseña incorrecta", Color.Red);
                LabelStateUtil.SetVisibilidad(LblEstado, visible);
                BtnConfirmar.Enabled = true;
            }

            else
            {
                MessageBox.Show($"{errores.Mensaje}", "Validación de contraseña", MessageBoxButtons.OK, MessageBoxIcon.Error);
                BtnConfirmar.Enabled = true;
            }
        }

        private async void BtnConfirmarUsuario_Click(object sender, EventArgs e)
        {

            if (!ValidarCampos())
                return;

            //Logica y datos

            LabelStateUtil.SetStatus(LblEstado, "Guardando nombre de usuario...", Color.Black);
            LabelStateUtil.SetVisibilidad(LblEstado, visible);
            BtnConfirmarUsuario.Enabled = false;

            //Delay Real

            errores = await lUsuarios.UpdateUser(TxtNuevoUsuario.Text, Sesion.Actual.IdUsuario);
            await Task.Delay(100);

            if (errores.EstadoError)
            {
                LabelStateUtil.SetStatus(LblEstado, "Nombre de usuario guardado", Color.Green);
                await Task.Delay(1000);
                LabelStateUtil.SetVisibilidad(LblEstado, oculto);
                BtnConfirmar.Enabled = true;

                Usuarios usuario = new Usuarios()
                {
                    Usuario = TxtNuevoUsuario.Text,
                    Contraseña = TxtClaveActual.Text,
                };

                errores = await lUsuarios.IniciarSesion(usuario);
                await Task.Delay(100);

                this.FindForm()!.Close();
            }

            else
            {
                MessageBox.Show($"{errores.Mensaje}", "Actualización de nombre de usuario", MessageBoxButtons.OK, MessageBoxIcon.Error);
                BtnConfirmar.Enabled = true;
            }
        }

        private void BtnVolver_Click(object sender, EventArgs e)
        {
            Form form = this.FindForm()!;
            form.Close();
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
                { TxtNuevoUsuario, "Nuevo usuario"}
            };

            return CamposVacios.Start(campos, ErrValidacion);
        }

        #endregion
    }


}
