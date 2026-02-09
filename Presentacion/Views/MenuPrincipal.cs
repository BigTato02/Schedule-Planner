using Entidades;
using Presentacion.Funciones;
using System.Diagnostics.Eventing.Reader;
using System.Runtime.InteropServices;

namespace Presentacion.Views
{
    public partial class MenuPrincipal : Form
    {

        #region Atributos
        private int borderSize = 2;
        #endregion

        #region Propiedades
        public bool CierreSesion { get; set; }
        #endregion

        public MenuPrincipal()
        {
            InitializeComponent();
            DoubleBuffer.HabilitarOptimizado(this, true);
            DiseñoOriginal();
            this.Padding = new Padding(borderSize);
            this.BackColor = Color.FromArgb(85, 85, 85);

            AbrirFormulario(new Index());
        }

        #region Metodo para quitar borde de ventana
        protected override void WndProc(ref Message m)
        {
            int WM_NCCALCSIZE = 0x0083;

            if (m.Msg == WM_NCCALCSIZE && m.WParam.ToInt32() == 1)
                return;
            base.WndProc(ref m);
        }
        #endregion

        #region Metodos para Abrir SubMenu y Cerrar SubMenu

        private void DiseñoOriginal()
        {
            PnlSubMenuOpcUsuarios.Visible = false;
            PnlSubMenuDocentes.Visible = false;
            PnlSubMenuMaterias.Visible = false;
            PnlSubMenuHorarios.Visible = false;
        }

        private void ShowSubMenu(Panel subMenu)
        {
            if (subMenu.Visible == false)
            {
                HideSubMenu();
                subMenu.Visible = true;
            }
            else
            {
                subMenu.Visible = false;
            }
        }
        private void HideSubMenu()
        {
            if (PnlSubMenuOpcUsuarios.Visible == true)
                PnlSubMenuOpcUsuarios.Visible = false;

            if (PnlSubMenuDocentes.Visible == true)
                PnlSubMenuDocentes.Visible = false;

            if (PnlSubMenuMaterias.Visible == true)
                PnlSubMenuMaterias.Visible = false;

            if (PnlSubMenuHorarios.Visible == true)
                PnlSubMenuHorarios.Visible = false;
        }

        private void AbrirFormulario(UserControl formulario)
        {

            if (PnlContenedor.Controls.Count > 0 && PnlContenedor.Controls[0] is IDisposable dispo)
            {
                dispo.Dispose(); //Cerrar conexiones
            }

            PnlContenedor.Controls.Clear();
            formulario.Dock = DockStyle.Fill;
            PnlContenedor.Controls.Add(formulario);
        }


        #endregion

        //Modulos

        #region Modulo Opciones de Usuario

        private void PicUsuario_Click(object sender, EventArgs e)
        {
            ShowSubMenu(PnlSubMenuOpcUsuarios);
        }

        private void BtnVerUsuarios_Click(object sender, EventArgs e)
        {
            HideSubMenu();
            AbrirFormulario(new PerfilDelUsuario());
        }

        private void BtnCambiarUsuario_Click(object sender, EventArgs e)
        {
            HideSubMenu();

            CambiarNombre cambiar = new CambiarNombre();
            cambiar.ShowDialog();

            LblUsuario.Text = Sesion.Actual.Usuario;
            LblRol.Text = Sesion.Actual.Rol;
        }

        private void BtnCambiarClave_Click(object sender, EventArgs e)
        {
            HideSubMenu();
            CambioDeClave cambiar = new CambioDeClave();
            cambiar.ShowDialog();
        }

        private void BtnCerrarSesion_Click(object sender, EventArgs e)
        {
            HideSubMenu();
            CerrarSesion cerrar = new CerrarSesion();

            DialogResult res = cerrar.ShowDialog();

            if (res == DialogResult.OK)
            {
                CierreSesion = true;

                this.Close();
                Application.Exit();
            }
        }

        #endregion

        #region Modulo de Docentes

        private void BtnDocentes_Click(object sender, EventArgs e)
        {
            ShowSubMenu(PnlSubMenuDocentes);
        }

        private void BtnVerDocentes_Click(object sender, EventArgs e)
        {
            HideSubMenu();
            AbrirFormulario(new ListadoDeDocentes());
        }

        private void BtnAgregarDocentes_Click(object sender, EventArgs e)
        {
            HideSubMenu();

            AggDocentes agregardocente = new AggDocentes();

            DialogResult res = agregardocente.ShowDialog();

            if (res == DialogResult.OK)
            {
                AbrirFormulario(new ListadoDeDocentes());
            }
        }
        #endregion

        #region Modulo de Asignaturas

        private void BtnAsignaturas_Click(object sender, EventArgs e)
        {
            ShowSubMenu(PnlSubMenuMaterias);
        }

        private void BtnVerMateria_Click(object sender, EventArgs e)
        {
            HideSubMenu();
            AbrirFormulario(new ListadoDeAsignaturas());
        }

        private void BtnAgregarMateria_Click(object sender, EventArgs e)
        {
            HideSubMenu();

            AggAsignaturas agregarasignatura = new AggAsignaturas();

            DialogResult res = agregarasignatura.ShowDialog();

            if (res == DialogResult.OK)
            {
                AbrirFormulario(new ListadoDeAsignaturas());
            }
        }

        private void BtnAsignarMateria_Click(object sender, EventArgs e)
        {
            HideSubMenu();

            AsignacionDeMaterias asignarmateria = new AsignacionDeMaterias();

            DialogResult res = asignarmateria.ShowDialog();

            if (res == DialogResult.OK)
            {
                AbrirFormulario(new ListadoDeAsignaturas());
            }
        }

        private void BtnEliminarMateria_Click(object sender, EventArgs e)
        {
            HideSubMenu();
        }

        #endregion

        #region Modulo de Horarios
        private void BtnHorarios_Click(object sender, EventArgs e)
        {
            ShowSubMenu(PnlSubMenuHorarios);
        }

        private void BtnCrearManualmente_Click(object sender, EventArgs e)
        {
            HideSubMenu();
            ElegirHorarioManual elegir = new ElegirHorarioManual();

            DialogResult res = elegir.ShowDialog();

            if (res == DialogResult.Yes)
            {
                AbrirFormulario(new HorarioAsignaturasManual());
            }
            if (res == DialogResult.No)
            {
                AbrirFormulario(new HorarioDocentesManual());
            }
        }

        private void BtnCrearAutomaticamente_Click(object sender, EventArgs e)
        {
            HideSubMenu();
            AbrirFormulario(new HorarioAsignaturasAutomatico());
        }
        #endregion

        #region Modulo de Informes



        #endregion

        #region Modulo Acerca de

        private void BtnAcercade_Click(object sender, EventArgs e)
        {
            HideSubMenu();

            AbrirFormulario(new AcercaDe());
        }

        #endregion

        //Eventos

        #region Evento MouseDown


        private void PnlSuperior_MouseDown(object sender, MouseEventArgs e)
        {
            MoverFormulario.ReleaseCapture();
            MoverFormulario.SendMessage(this.Handle, MoverFormulario.WM_NCLBUTTONDOWN, (IntPtr)MoverFormulario.HT_CAPTION, IntPtr.Zero);
        }

        #endregion

        #region Evento Click

        private void BtnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
            Application.Exit();
        }

        private void BtnMinimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void BtnMaximizar_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Normal)

            {
                this.WindowState = FormWindowState.Maximized;
            }

            else
            {
                this.WindowState = FormWindowState.Normal;
            }
        }

        private void BtnInicio_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new Index());
        }

        #endregion

        #region Evento Resize

        private void MenuPrincipal_Resize(object sender, EventArgs e)
        {
            switch (this.WindowState)
            {
                case FormWindowState.Maximized:
                    this.Padding = new Padding(8, 8, 8, 0); break;

                case FormWindowState.Normal:
                    if (this.Padding.Top != borderSize)
                        this.Padding = new Padding(borderSize); break;
            }
        }

        #endregion

        #region Evento Load
        private void MenuPrincipal_Load(object sender, EventArgs e)
        {
            LblUsuario.Text = Sesion.Actual.Usuario;
            LblRol.Text = Sesion.Actual.Rol;
        }

        #endregion
    }
}
