 using Entidades;
using Logica;
using Presentacion.Funciones;
using Presentacion.Utilidades;
using Presentacion.Validaciones;

namespace Presentacion.Views
{
    public partial class Login : Form
    {
        #region Atributos
        private bool visible = true;
        private bool oculto = false;
        #endregion

        #region Instancias
        private readonly L_ConexionBD logica = new L_ConexionBD();
        private readonly L_Usuarios lUsuarios = new L_Usuarios();
        private Errores errores = new Errores();
        #endregion

        #region Propiedades

        public bool InicioCorrecto { get; set; }

        #endregion

        public Login()
        {
            InitializeComponent();
        }

        //Botones

        #region Boton Iniciar Sesión
        private async void KbtnIniciarSesion_Click(object sender, EventArgs e)
        {
            if (!ValidarCamposVacios())
                return;

            LabelStateUtil.SetStatus(LblEstado, "Validando credenciales...", Color.Black);
            LabelStateUtil.SetVisibilidad(LblEstado, visible);
            KbtnIniciarSesion.Enabled = false;

            Usuarios credencial = new Usuarios()
            {
                Usuario = TxtUsuario.Text.Trim(),
                Contraseña = TxtClave.Text
            };

            //Delay Real

            errores = await lUsuarios.IniciarSesion(credencial);
            await Task.Delay(100);

            if (errores.EstadoError)
            {
                LabelStateUtil.SetStatus(LblEstado, "Credenciales correctas", Color.Green);
                await Task.Delay(1000);
                LabelStateUtil.SetVisibilidad(LblEstado, oculto);
                InicioCorrecto = true;
                this.Close();
                Application.Exit();
            }

            else if (errores.Mensaje.Contains("incorrecta"))
            {
                LabelStateUtil.SetStatus(LblEstado, "Credenciales incorrectas", Color.Red);
                LabelStateUtil.SetVisibilidad(LblEstado, visible);
                KbtnIniciarSesion.Enabled = true;
            }

            else
            {
                MessageBox.Show($"{errores.Mensaje}", "Validación de credenciales", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LabelStateUtil.SetVisibilidad(LblEstado, oculto);
                KbtnIniciarSesion.Enabled = true;
            }
        }
        #endregion

        #region Boton Cerrar
        private void BtnCerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        #endregion

        //Metodos

        #region Metodos internos
        private bool ValidarCamposVacios()
        {
            Dictionary<Control, string> campos = new Dictionary<Control, string>()
            {
                {TxtUsuario, "Usuario" },
                {TxtClave, "Contraseña" }
            };
            return CamposVacios.Start(campos, errLogin);
        }
        #endregion

        //Eventos

        #region MouseDown
        private void PicImagenPrincipal_MouseDown1(object sender, MouseEventArgs e)
        {
            MoverFormulario.ReleaseCapture();
            MoverFormulario.SendMessage(this.Handle, MoverFormulario.WM_NCLBUTTONDOWN, (IntPtr)MoverFormulario.HT_CAPTION, IntPtr.Zero);
        }

        private void PnlPrincipal_MouseDown(object sender, MouseEventArgs e)
        {
            MoverFormulario.ReleaseCapture();
            MoverFormulario.SendMessage(this.Handle, MoverFormulario.WM_NCLBUTTONDOWN, (IntPtr)MoverFormulario.HT_CAPTION, IntPtr.Zero);
        }
        #endregion

        #region Click
        private void LnkOlvidoClave_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            RecuperarClaves recuperarclaves = new RecuperarClaves();
            recuperarclaves.ShowDialog();
            this.Show();
        }

        private async void lblProbarConexion_Click(object sender, EventArgs e)
        {
            Errores errores = new Errores();

            errores = await logica.ProbarConexion();

            if (errores.EstadoError)
            {
                MessageBox.Show($"{errores.Mensaje}", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show($"{errores.Mensaje}", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region CheckedChanged
        private void ChkMostrarClave_CheckedChanged(object sender, EventArgs e)
        {

            if (ChkMostrarClave.Checked)
            {
                TxtClave.UseSystemPasswordChar = false; // Mostrar
            }
            else
            {
                TxtClave.UseSystemPasswordChar = true;  // Ocultar
            }

        }

        #endregion
    }

}