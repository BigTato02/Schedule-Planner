namespace Presentacion.Views
{
    partial class MenuPrincipal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MenuPrincipal));
            PnlMenu = new Krypton.Toolkit.KryptonPanel();
            BtnAcercade = new Button();
            PnlSubMenuHorarios = new Krypton.Toolkit.KryptonPanel();
            BtnCrearAutomaticamente = new Button();
            BtnCrearManualmente = new Button();
            BtnHorarios = new Button();
            PnlSubMenuMaterias = new Krypton.Toolkit.KryptonPanel();
            BtnAsignarMateria = new Button();
            BtnVerMateria = new Button();
            BtnAsignaturas = new Button();
            PnlSubMenuDocentes = new Krypton.Toolkit.KryptonPanel();
            BtnAgregarDocentes = new Button();
            BtnVerDocentes = new Button();
            BtnDocentes = new Button();
            PnlEspacio = new Krypton.Toolkit.KryptonPanel();
            PnlSeparacion = new Krypton.Toolkit.KryptonPanel();
            PnlSesion = new Krypton.Toolkit.KryptonPanel();
            PnlSubMenuOpcUsuarios = new Krypton.Toolkit.KryptonPanel();
            BtnCerrarSesion = new Button();
            BtnCambiarClave = new Button();
            BtnCambiarUsuario = new Button();
            BtnVerUsuarios = new Button();
            PnlSesion2 = new Krypton.Toolkit.KryptonPanel();
            LblUsuario = new Label();
            LblRol = new Label();
            PicUsuario = new PictureBox();
            PnlSuperior = new Krypton.Toolkit.KryptonPanel();
            BtnInicio = new Button();
            BtnMinimizar = new Button();
            BtnMaximizar = new Button();
            BtnCerrar = new Button();
            PnlContenedor = new Krypton.Toolkit.KryptonPanel();
            ((System.ComponentModel.ISupportInitialize)PnlMenu).BeginInit();
            PnlMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)PnlSubMenuHorarios).BeginInit();
            PnlSubMenuHorarios.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)PnlSubMenuMaterias).BeginInit();
            PnlSubMenuMaterias.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)PnlSubMenuDocentes).BeginInit();
            PnlSubMenuDocentes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)PnlEspacio).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PnlSeparacion).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PnlSesion).BeginInit();
            PnlSesion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)PnlSubMenuOpcUsuarios).BeginInit();
            PnlSubMenuOpcUsuarios.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)PnlSesion2).BeginInit();
            PnlSesion2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)PicUsuario).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PnlSuperior).BeginInit();
            PnlSuperior.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)PnlContenedor).BeginInit();
            SuspendLayout();
            // 
            // PnlMenu
            // 
            PnlMenu.AutoScroll = true;
            PnlMenu.Controls.Add(BtnAcercade);
            PnlMenu.Controls.Add(PnlSubMenuHorarios);
            PnlMenu.Controls.Add(BtnHorarios);
            PnlMenu.Controls.Add(PnlSubMenuMaterias);
            PnlMenu.Controls.Add(BtnAsignaturas);
            PnlMenu.Controls.Add(PnlSubMenuDocentes);
            PnlMenu.Controls.Add(BtnDocentes);
            PnlMenu.Controls.Add(PnlEspacio);
            PnlMenu.Controls.Add(PnlSeparacion);
            PnlMenu.Controls.Add(PnlSesion);
            PnlMenu.Dock = DockStyle.Left;
            PnlMenu.Location = new Point(0, 0);
            PnlMenu.Name = "PnlMenu";
            PnlMenu.Size = new Size(300, 553);
            PnlMenu.StateCommon.Color1 = Color.FromArgb(1, 0, 138);
            PnlMenu.StateCommon.Color2 = Color.FromArgb(1, 0, 138);
            PnlMenu.StateCommon.ColorAngle = 0F;
            PnlMenu.StateCommon.GraphicsHint = Krypton.Toolkit.PaletteGraphicsHint.None;
            PnlMenu.TabIndex = 0;
            // 
            // BtnAcercade
            // 
            BtnAcercade.BackColor = Color.Transparent;
            BtnAcercade.Cursor = Cursors.Hand;
            BtnAcercade.Dock = DockStyle.Top;
            BtnAcercade.FlatAppearance.BorderSize = 0;
            BtnAcercade.FlatStyle = FlatStyle.Flat;
            BtnAcercade.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnAcercade.Image = (Image)resources.GetObject("BtnAcercade.Image");
            BtnAcercade.ImageAlign = ContentAlignment.MiddleLeft;
            BtnAcercade.Location = new Point(0, 886);
            BtnAcercade.Name = "BtnAcercade";
            BtnAcercade.Padding = new Padding(45, 0, 20, 0);
            BtnAcercade.Size = new Size(279, 60);
            BtnAcercade.TabIndex = 11;
            BtnAcercade.Text = "    Acerca de";
            BtnAcercade.UseVisualStyleBackColor = false;
            BtnAcercade.Click += BtnAcercade_Click;
            // 
            // PnlSubMenuHorarios
            // 
            PnlSubMenuHorarios.Controls.Add(BtnCrearAutomaticamente);
            PnlSubMenuHorarios.Controls.Add(BtnCrearManualmente);
            PnlSubMenuHorarios.Dock = DockStyle.Top;
            PnlSubMenuHorarios.Location = new Point(0, 766);
            PnlSubMenuHorarios.Name = "PnlSubMenuHorarios";
            PnlSubMenuHorarios.Size = new Size(279, 120);
            PnlSubMenuHorarios.StateCommon.Color1 = Color.Transparent;
            PnlSubMenuHorarios.StateCommon.Color2 = Color.Transparent;
            PnlSubMenuHorarios.StateCommon.ColorAngle = 0F;
            PnlSubMenuHorarios.TabIndex = 9;
            // 
            // BtnCrearAutomaticamente
            // 
            BtnCrearAutomaticamente.BackColor = Color.Transparent;
            BtnCrearAutomaticamente.Cursor = Cursors.Hand;
            BtnCrearAutomaticamente.Dock = DockStyle.Top;
            BtnCrearAutomaticamente.FlatAppearance.BorderSize = 0;
            BtnCrearAutomaticamente.FlatStyle = FlatStyle.Flat;
            BtnCrearAutomaticamente.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnCrearAutomaticamente.Image = (Image)resources.GetObject("BtnCrearAutomaticamente.Image");
            BtnCrearAutomaticamente.ImageAlign = ContentAlignment.MiddleLeft;
            BtnCrearAutomaticamente.Location = new Point(0, 60);
            BtnCrearAutomaticamente.Name = "BtnCrearAutomaticamente";
            BtnCrearAutomaticamente.Padding = new Padding(30, 0, 0, 0);
            BtnCrearAutomaticamente.Size = new Size(279, 60);
            BtnCrearAutomaticamente.TabIndex = 9;
            BtnCrearAutomaticamente.Text = " Crear automáticamente";
            BtnCrearAutomaticamente.UseVisualStyleBackColor = false;
            BtnCrearAutomaticamente.Click += BtnCrearAutomaticamente_Click;
            // 
            // BtnCrearManualmente
            // 
            BtnCrearManualmente.BackColor = Color.Transparent;
            BtnCrearManualmente.Cursor = Cursors.Hand;
            BtnCrearManualmente.Dock = DockStyle.Top;
            BtnCrearManualmente.FlatAppearance.BorderSize = 0;
            BtnCrearManualmente.FlatStyle = FlatStyle.Flat;
            BtnCrearManualmente.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnCrearManualmente.Image = (Image)resources.GetObject("BtnCrearManualmente.Image");
            BtnCrearManualmente.ImageAlign = ContentAlignment.MiddleLeft;
            BtnCrearManualmente.Location = new Point(0, 0);
            BtnCrearManualmente.Name = "BtnCrearManualmente";
            BtnCrearManualmente.Padding = new Padding(35, 0, 3, 0);
            BtnCrearManualmente.Size = new Size(279, 60);
            BtnCrearManualmente.TabIndex = 8;
            BtnCrearManualmente.Text = " Crear manualmente";
            BtnCrearManualmente.UseVisualStyleBackColor = false;
            BtnCrearManualmente.Click += BtnCrearManualmente_Click;
            // 
            // BtnHorarios
            // 
            BtnHorarios.BackColor = Color.Transparent;
            BtnHorarios.Cursor = Cursors.Hand;
            BtnHorarios.Dock = DockStyle.Top;
            BtnHorarios.FlatAppearance.BorderSize = 0;
            BtnHorarios.FlatStyle = FlatStyle.Flat;
            BtnHorarios.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnHorarios.Image = (Image)resources.GetObject("BtnHorarios.Image");
            BtnHorarios.ImageAlign = ContentAlignment.MiddleLeft;
            BtnHorarios.Location = new Point(0, 706);
            BtnHorarios.Name = "BtnHorarios";
            BtnHorarios.Padding = new Padding(45, 0, 20, 0);
            BtnHorarios.Size = new Size(279, 60);
            BtnHorarios.TabIndex = 8;
            BtnHorarios.Text = "    Horarios";
            BtnHorarios.UseVisualStyleBackColor = false;
            BtnHorarios.Click += BtnHorarios_Click;
            // 
            // PnlSubMenuMaterias
            // 
            PnlSubMenuMaterias.Controls.Add(BtnAsignarMateria);
            PnlSubMenuMaterias.Controls.Add(BtnVerMateria);
            PnlSubMenuMaterias.Dock = DockStyle.Top;
            PnlSubMenuMaterias.Location = new Point(0, 586);
            PnlSubMenuMaterias.Name = "PnlSubMenuMaterias";
            PnlSubMenuMaterias.Size = new Size(279, 120);
            PnlSubMenuMaterias.StateCommon.Color1 = Color.Transparent;
            PnlSubMenuMaterias.StateCommon.Color2 = Color.Transparent;
            PnlSubMenuMaterias.StateCommon.ColorAngle = 0F;
            PnlSubMenuMaterias.TabIndex = 7;
            // 
            // BtnAsignarMateria
            // 
            BtnAsignarMateria.BackColor = Color.Transparent;
            BtnAsignarMateria.Cursor = Cursors.Hand;
            BtnAsignarMateria.Dock = DockStyle.Top;
            BtnAsignarMateria.FlatAppearance.BorderSize = 0;
            BtnAsignarMateria.FlatStyle = FlatStyle.Flat;
            BtnAsignarMateria.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnAsignarMateria.Image = (Image)resources.GetObject("BtnAsignarMateria.Image");
            BtnAsignarMateria.ImageAlign = ContentAlignment.MiddleLeft;
            BtnAsignarMateria.Location = new Point(0, 60);
            BtnAsignarMateria.Name = "BtnAsignarMateria";
            BtnAsignarMateria.Padding = new Padding(80, 0, 40, 0);
            BtnAsignarMateria.Size = new Size(279, 60);
            BtnAsignarMateria.TabIndex = 9;
            BtnAsignarMateria.Text = "Asignar";
            BtnAsignarMateria.UseVisualStyleBackColor = false;
            BtnAsignarMateria.Click += BtnAsignarMateria_Click;
            // 
            // BtnVerMateria
            // 
            BtnVerMateria.BackColor = Color.Transparent;
            BtnVerMateria.Cursor = Cursors.Hand;
            BtnVerMateria.Dock = DockStyle.Top;
            BtnVerMateria.FlatAppearance.BorderSize = 0;
            BtnVerMateria.FlatStyle = FlatStyle.Flat;
            BtnVerMateria.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnVerMateria.Image = (Image)resources.GetObject("BtnVerMateria.Image");
            BtnVerMateria.ImageAlign = ContentAlignment.MiddleLeft;
            BtnVerMateria.Location = new Point(0, 0);
            BtnVerMateria.Name = "BtnVerMateria";
            BtnVerMateria.Padding = new Padding(80, 0, 75, 0);
            BtnVerMateria.Size = new Size(279, 60);
            BtnVerMateria.TabIndex = 7;
            BtnVerMateria.Text = "Ver";
            BtnVerMateria.UseVisualStyleBackColor = false;
            BtnVerMateria.Click += BtnVerMateria_Click;
            // 
            // BtnAsignaturas
            // 
            BtnAsignaturas.BackColor = Color.Transparent;
            BtnAsignaturas.Cursor = Cursors.Hand;
            BtnAsignaturas.Dock = DockStyle.Top;
            BtnAsignaturas.FlatAppearance.BorderSize = 0;
            BtnAsignaturas.FlatStyle = FlatStyle.Flat;
            BtnAsignaturas.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnAsignaturas.Image = (Image)resources.GetObject("BtnAsignaturas.Image");
            BtnAsignaturas.ImageAlign = ContentAlignment.MiddleLeft;
            BtnAsignaturas.Location = new Point(0, 526);
            BtnAsignaturas.Name = "BtnAsignaturas";
            BtnAsignaturas.Padding = new Padding(45, 0, 20, 0);
            BtnAsignaturas.Size = new Size(279, 60);
            BtnAsignaturas.TabIndex = 6;
            BtnAsignaturas.Text = "    Asignaturas";
            BtnAsignaturas.UseVisualStyleBackColor = false;
            BtnAsignaturas.Click += BtnAsignaturas_Click;
            // 
            // PnlSubMenuDocentes
            // 
            PnlSubMenuDocentes.Controls.Add(BtnAgregarDocentes);
            PnlSubMenuDocentes.Controls.Add(BtnVerDocentes);
            PnlSubMenuDocentes.Dock = DockStyle.Top;
            PnlSubMenuDocentes.Location = new Point(0, 406);
            PnlSubMenuDocentes.Name = "PnlSubMenuDocentes";
            PnlSubMenuDocentes.Size = new Size(279, 120);
            PnlSubMenuDocentes.StateCommon.Color1 = Color.Transparent;
            PnlSubMenuDocentes.StateCommon.Color2 = Color.Transparent;
            PnlSubMenuDocentes.StateCommon.ColorAngle = 0F;
            PnlSubMenuDocentes.TabIndex = 3;
            // 
            // BtnAgregarDocentes
            // 
            BtnAgregarDocentes.BackColor = Color.Transparent;
            BtnAgregarDocentes.Cursor = Cursors.Hand;
            BtnAgregarDocentes.Dock = DockStyle.Top;
            BtnAgregarDocentes.FlatAppearance.BorderSize = 0;
            BtnAgregarDocentes.FlatStyle = FlatStyle.Flat;
            BtnAgregarDocentes.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnAgregarDocentes.Image = (Image)resources.GetObject("BtnAgregarDocentes.Image");
            BtnAgregarDocentes.ImageAlign = ContentAlignment.MiddleLeft;
            BtnAgregarDocentes.Location = new Point(0, 60);
            BtnAgregarDocentes.Name = "BtnAgregarDocentes";
            BtnAgregarDocentes.Padding = new Padding(80, 0, 35, 0);
            BtnAgregarDocentes.Size = new Size(279, 60);
            BtnAgregarDocentes.TabIndex = 3;
            BtnAgregarDocentes.Text = "Agregar";
            BtnAgregarDocentes.UseVisualStyleBackColor = false;
            BtnAgregarDocentes.Click += BtnAgregarDocentes_Click;
            // 
            // BtnVerDocentes
            // 
            BtnVerDocentes.BackColor = Color.Transparent;
            BtnVerDocentes.Cursor = Cursors.Hand;
            BtnVerDocentes.Dock = DockStyle.Top;
            BtnVerDocentes.FlatAppearance.BorderSize = 0;
            BtnVerDocentes.FlatStyle = FlatStyle.Flat;
            BtnVerDocentes.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnVerDocentes.Image = (Image)resources.GetObject("BtnVerDocentes.Image");
            BtnVerDocentes.ImageAlign = ContentAlignment.MiddleLeft;
            BtnVerDocentes.Location = new Point(0, 0);
            BtnVerDocentes.Name = "BtnVerDocentes";
            BtnVerDocentes.Padding = new Padding(80, 0, 80, 0);
            BtnVerDocentes.Size = new Size(279, 60);
            BtnVerDocentes.TabIndex = 2;
            BtnVerDocentes.Text = "Ver";
            BtnVerDocentes.UseVisualStyleBackColor = false;
            BtnVerDocentes.Click += BtnVerDocentes_Click;
            // 
            // BtnDocentes
            // 
            BtnDocentes.BackColor = Color.Transparent;
            BtnDocentes.Cursor = Cursors.Hand;
            BtnDocentes.Dock = DockStyle.Top;
            BtnDocentes.FlatAppearance.BorderSize = 0;
            BtnDocentes.FlatStyle = FlatStyle.Flat;
            BtnDocentes.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnDocentes.Image = (Image)resources.GetObject("BtnDocentes.Image");
            BtnDocentes.ImageAlign = ContentAlignment.MiddleLeft;
            BtnDocentes.Location = new Point(0, 346);
            BtnDocentes.Name = "BtnDocentes";
            BtnDocentes.Padding = new Padding(50, 0, 30, 0);
            BtnDocentes.Size = new Size(279, 60);
            BtnDocentes.TabIndex = 1;
            BtnDocentes.Text = "   Docentes";
            BtnDocentes.UseVisualStyleBackColor = false;
            BtnDocentes.Click += BtnDocentes_Click;
            // 
            // PnlEspacio
            // 
            PnlEspacio.Dock = DockStyle.Top;
            PnlEspacio.Location = new Point(0, 316);
            PnlEspacio.Name = "PnlEspacio";
            PnlEspacio.Size = new Size(279, 30);
            PnlEspacio.StateCommon.Color1 = Color.Transparent;
            PnlEspacio.StateCommon.Color2 = Color.Transparent;
            PnlEspacio.StateCommon.ColorAngle = 0F;
            PnlEspacio.TabIndex = 2;
            // 
            // PnlSeparacion
            // 
            PnlSeparacion.Dock = DockStyle.Top;
            PnlSeparacion.Location = new Point(0, 315);
            PnlSeparacion.Name = "PnlSeparacion";
            PnlSeparacion.Size = new Size(279, 1);
            PnlSeparacion.StateCommon.Color1 = Color.LightGray;
            PnlSeparacion.StateCommon.Color2 = Color.DimGray;
            PnlSeparacion.StateCommon.ColorAngle = 160F;
            PnlSeparacion.StateCommon.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Dashed;
            PnlSeparacion.TabIndex = 1;
            // 
            // PnlSesion
            // 
            PnlSesion.AutoSize = true;
            PnlSesion.Controls.Add(PnlSubMenuOpcUsuarios);
            PnlSesion.Controls.Add(PnlSesion2);
            PnlSesion.Dock = DockStyle.Top;
            PnlSesion.Location = new Point(0, 0);
            PnlSesion.Name = "PnlSesion";
            PnlSesion.Size = new Size(279, 315);
            PnlSesion.StateCommon.Color1 = Color.Transparent;
            PnlSesion.StateCommon.Color2 = Color.Transparent;
            PnlSesion.StateCommon.ColorAngle = 0F;
            PnlSesion.TabIndex = 0;
            // 
            // PnlSubMenuOpcUsuarios
            // 
            PnlSubMenuOpcUsuarios.Controls.Add(BtnCerrarSesion);
            PnlSubMenuOpcUsuarios.Controls.Add(BtnCambiarClave);
            PnlSubMenuOpcUsuarios.Controls.Add(BtnCambiarUsuario);
            PnlSubMenuOpcUsuarios.Controls.Add(BtnVerUsuarios);
            PnlSubMenuOpcUsuarios.Dock = DockStyle.Top;
            PnlSubMenuOpcUsuarios.Location = new Point(0, 75);
            PnlSubMenuOpcUsuarios.Name = "PnlSubMenuOpcUsuarios";
            PnlSubMenuOpcUsuarios.Size = new Size(279, 240);
            PnlSubMenuOpcUsuarios.StateCommon.Color1 = Color.Transparent;
            PnlSubMenuOpcUsuarios.StateCommon.Color2 = Color.Transparent;
            PnlSubMenuOpcUsuarios.StateCommon.ColorAngle = 0F;
            PnlSubMenuOpcUsuarios.TabIndex = 4;
            // 
            // BtnCerrarSesion
            // 
            BtnCerrarSesion.BackColor = Color.Transparent;
            BtnCerrarSesion.Cursor = Cursors.Hand;
            BtnCerrarSesion.Dock = DockStyle.Top;
            BtnCerrarSesion.FlatAppearance.BorderSize = 0;
            BtnCerrarSesion.FlatStyle = FlatStyle.Flat;
            BtnCerrarSesion.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnCerrarSesion.Image = (Image)resources.GetObject("BtnCerrarSesion.Image");
            BtnCerrarSesion.ImageAlign = ContentAlignment.MiddleLeft;
            BtnCerrarSesion.Location = new Point(0, 180);
            BtnCerrarSesion.Name = "BtnCerrarSesion";
            BtnCerrarSesion.Padding = new Padding(40, 0, 33, 0);
            BtnCerrarSesion.Size = new Size(279, 59);
            BtnCerrarSesion.TabIndex = 5;
            BtnCerrarSesion.Text = "Cerrar sesión";
            BtnCerrarSesion.UseVisualStyleBackColor = false;
            BtnCerrarSesion.Click += BtnCerrarSesion_Click;
            // 
            // BtnCambiarClave
            // 
            BtnCambiarClave.BackColor = Color.Transparent;
            BtnCambiarClave.Cursor = Cursors.Hand;
            BtnCambiarClave.Dock = DockStyle.Top;
            BtnCambiarClave.FlatAppearance.BorderSize = 0;
            BtnCambiarClave.FlatStyle = FlatStyle.Flat;
            BtnCambiarClave.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnCambiarClave.Image = (Image)resources.GetObject("BtnCambiarClave.Image");
            BtnCambiarClave.ImageAlign = ContentAlignment.MiddleLeft;
            BtnCambiarClave.Location = new Point(0, 120);
            BtnCambiarClave.Name = "BtnCambiarClave";
            BtnCambiarClave.Padding = new Padding(40, 0, 1, 0);
            BtnCambiarClave.Size = new Size(279, 60);
            BtnCambiarClave.TabIndex = 4;
            BtnCambiarClave.Text = "    Cambiar contraseña";
            BtnCambiarClave.UseVisualStyleBackColor = false;
            BtnCambiarClave.Click += BtnCambiarClave_Click;
            // 
            // BtnCambiarUsuario
            // 
            BtnCambiarUsuario.BackColor = Color.Transparent;
            BtnCambiarUsuario.Cursor = Cursors.Hand;
            BtnCambiarUsuario.Dock = DockStyle.Top;
            BtnCambiarUsuario.FlatAppearance.BorderSize = 0;
            BtnCambiarUsuario.FlatStyle = FlatStyle.Flat;
            BtnCambiarUsuario.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnCambiarUsuario.Image = (Image)resources.GetObject("BtnCambiarUsuario.Image");
            BtnCambiarUsuario.ImageAlign = ContentAlignment.MiddleLeft;
            BtnCambiarUsuario.Location = new Point(0, 60);
            BtnCambiarUsuario.Name = "BtnCambiarUsuario";
            BtnCambiarUsuario.Padding = new Padding(40, 0, 10, 0);
            BtnCambiarUsuario.Size = new Size(279, 60);
            BtnCambiarUsuario.TabIndex = 3;
            BtnCambiarUsuario.Text = "Cambiar usuario";
            BtnCambiarUsuario.UseVisualStyleBackColor = false;
            BtnCambiarUsuario.Click += BtnCambiarUsuario_Click;
            // 
            // BtnVerUsuarios
            // 
            BtnVerUsuarios.BackColor = Color.Transparent;
            BtnVerUsuarios.Cursor = Cursors.Hand;
            BtnVerUsuarios.Dock = DockStyle.Top;
            BtnVerUsuarios.FlatAppearance.BorderSize = 0;
            BtnVerUsuarios.FlatStyle = FlatStyle.Flat;
            BtnVerUsuarios.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnVerUsuarios.Image = (Image)resources.GetObject("BtnVerUsuarios.Image");
            BtnVerUsuarios.ImageAlign = ContentAlignment.MiddleLeft;
            BtnVerUsuarios.Location = new Point(0, 0);
            BtnVerUsuarios.Name = "BtnVerUsuarios";
            BtnVerUsuarios.Padding = new Padding(40, 0, 75, 0);
            BtnVerUsuarios.Size = new Size(279, 60);
            BtnVerUsuarios.TabIndex = 2;
            BtnVerUsuarios.Text = "Ver perfil";
            BtnVerUsuarios.UseVisualStyleBackColor = false;
            BtnVerUsuarios.Click += BtnVerUsuarios_Click;
            // 
            // PnlSesion2
            // 
            PnlSesion2.Controls.Add(LblUsuario);
            PnlSesion2.Controls.Add(LblRol);
            PnlSesion2.Controls.Add(PicUsuario);
            PnlSesion2.Dock = DockStyle.Top;
            PnlSesion2.Location = new Point(0, 0);
            PnlSesion2.Name = "PnlSesion2";
            PnlSesion2.Size = new Size(279, 75);
            PnlSesion2.StateCommon.Color1 = Color.Transparent;
            PnlSesion2.StateCommon.Color2 = Color.Transparent;
            PnlSesion2.StateCommon.ColorAngle = 0F;
            PnlSesion2.TabIndex = 3;
            // 
            // LblUsuario
            // 
            LblUsuario.Anchor = AnchorStyles.Left;
            LblUsuario.BackColor = Color.Transparent;
            LblUsuario.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblUsuario.Location = new Point(81, 10);
            LblUsuario.Name = "LblUsuario";
            LblUsuario.Size = new Size(138, 35);
            LblUsuario.TabIndex = 1;
            LblUsuario.Text = "Usuario";
            LblUsuario.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // LblRol
            // 
            LblRol.Anchor = AnchorStyles.Left;
            LblRol.BackColor = Color.Transparent;
            LblRol.Font = new Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblRol.Location = new Point(83, 40);
            LblRol.Name = "LblRol";
            LblRol.Size = new Size(147, 32);
            LblRol.TabIndex = 2;
            LblRol.Text = "Rol";
            LblRol.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // PicUsuario
            // 
            PicUsuario.Anchor = AnchorStyles.Left;
            PicUsuario.BackColor = Color.Transparent;
            PicUsuario.Cursor = Cursors.Hand;
            PicUsuario.Image = (Image)resources.GetObject("PicUsuario.Image");
            PicUsuario.Location = new Point(29, 19);
            PicUsuario.Name = "PicUsuario";
            PicUsuario.Size = new Size(35, 35);
            PicUsuario.TabIndex = 0;
            PicUsuario.TabStop = false;
            PicUsuario.Click += PicUsuario_Click;
            // 
            // PnlSuperior
            // 
            PnlSuperior.Controls.Add(BtnInicio);
            PnlSuperior.Controls.Add(BtnMinimizar);
            PnlSuperior.Controls.Add(BtnMaximizar);
            PnlSuperior.Controls.Add(BtnCerrar);
            PnlSuperior.Dock = DockStyle.Top;
            PnlSuperior.Location = new Point(300, 0);
            PnlSuperior.Name = "PnlSuperior";
            PnlSuperior.Size = new Size(482, 31);
            PnlSuperior.StateCommon.Color1 = Color.FromArgb(85, 85, 85);
            PnlSuperior.StateCommon.Color2 = Color.FromArgb(85, 85, 85);
            PnlSuperior.StateCommon.ColorAngle = 0F;
            PnlSuperior.TabIndex = 3;
            PnlSuperior.MouseDown += PnlSuperior_MouseDown;
            // 
            // BtnInicio
            // 
            BtnInicio.Anchor = AnchorStyles.Left;
            BtnInicio.BackColor = Color.Transparent;
            BtnInicio.Cursor = Cursors.Hand;
            BtnInicio.FlatAppearance.BorderSize = 0;
            BtnInicio.FlatAppearance.MouseOverBackColor = Color.FromArgb(127, 127, 127);
            BtnInicio.FlatStyle = FlatStyle.Flat;
            BtnInicio.Image = (Image)resources.GetObject("BtnInicio.Image");
            BtnInicio.Location = new Point(5, 3);
            BtnInicio.Name = "BtnInicio";
            BtnInicio.Size = new Size(25, 25);
            BtnInicio.TabIndex = 3;
            BtnInicio.UseVisualStyleBackColor = false;
            BtnInicio.Click += BtnInicio_Click;
            // 
            // BtnMinimizar
            // 
            BtnMinimizar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnMinimizar.BackColor = Color.Transparent;
            BtnMinimizar.Cursor = Cursors.Hand;
            BtnMinimizar.FlatAppearance.BorderSize = 0;
            BtnMinimizar.FlatAppearance.MouseOverBackColor = Color.FromArgb(127, 127, 127);
            BtnMinimizar.FlatStyle = FlatStyle.Flat;
            BtnMinimizar.Image = (Image)resources.GetObject("BtnMinimizar.Image");
            BtnMinimizar.Location = new Point(398, 2);
            BtnMinimizar.Name = "BtnMinimizar";
            BtnMinimizar.Size = new Size(25, 25);
            BtnMinimizar.TabIndex = 2;
            BtnMinimizar.UseVisualStyleBackColor = false;
            BtnMinimizar.Click += BtnMinimizar_Click;
            // 
            // BtnMaximizar
            // 
            BtnMaximizar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnMaximizar.BackColor = Color.Transparent;
            BtnMaximizar.Cursor = Cursors.Hand;
            BtnMaximizar.FlatAppearance.BorderSize = 0;
            BtnMaximizar.FlatAppearance.MouseOverBackColor = Color.FromArgb(127, 127, 127);
            BtnMaximizar.FlatStyle = FlatStyle.Flat;
            BtnMaximizar.Image = (Image)resources.GetObject("BtnMaximizar.Image");
            BtnMaximizar.Location = new Point(426, 3);
            BtnMaximizar.Name = "BtnMaximizar";
            BtnMaximizar.Size = new Size(25, 25);
            BtnMaximizar.TabIndex = 1;
            BtnMaximizar.UseVisualStyleBackColor = false;
            BtnMaximizar.Click += BtnMaximizar_Click;
            // 
            // BtnCerrar
            // 
            BtnCerrar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnCerrar.BackColor = Color.Transparent;
            BtnCerrar.Cursor = Cursors.Hand;
            BtnCerrar.FlatAppearance.BorderSize = 0;
            BtnCerrar.FlatAppearance.MouseOverBackColor = Color.FromArgb(127, 127, 127);
            BtnCerrar.FlatStyle = FlatStyle.Flat;
            BtnCerrar.Image = Properties.Resources.x__1_;
            BtnCerrar.Location = new Point(451, 3);
            BtnCerrar.Name = "BtnCerrar";
            BtnCerrar.Size = new Size(25, 25);
            BtnCerrar.TabIndex = 0;
            BtnCerrar.UseVisualStyleBackColor = false;
            BtnCerrar.Click += BtnCerrar_Click;
            // 
            // PnlContenedor
            // 
            PnlContenedor.Dock = DockStyle.Fill;
            PnlContenedor.Location = new Point(300, 31);
            PnlContenedor.Name = "PnlContenedor";
            PnlContenedor.Size = new Size(482, 522);
            PnlContenedor.StateCommon.Color1 = Color.LightGray;
            PnlContenedor.StateCommon.Color2 = Color.LightGray;
            PnlContenedor.StateCommon.ColorAngle = 0F;
            PnlContenedor.TabIndex = 4;
            // 
            // MenuPrincipal
            // 
            AutoScaleMode = AutoScaleMode.None;
            AutoScroll = true;
            BackColor = Color.White;
            ClientSize = new Size(782, 553);
            Controls.Add(PnlContenedor);
            Controls.Add(PnlSuperior);
            Controls.Add(PnlMenu);
            DoubleBuffered = true;
            ForeColor = Color.White;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimumSize = new Size(800, 600);
            Name = "MenuPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MenuPrincipal";
            Load += MenuPrincipal_Load;
            Resize += MenuPrincipal_Resize;
            ((System.ComponentModel.ISupportInitialize)PnlMenu).EndInit();
            PnlMenu.ResumeLayout(false);
            PnlMenu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)PnlSubMenuHorarios).EndInit();
            PnlSubMenuHorarios.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)PnlSubMenuMaterias).EndInit();
            PnlSubMenuMaterias.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)PnlSubMenuDocentes).EndInit();
            PnlSubMenuDocentes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)PnlEspacio).EndInit();
            ((System.ComponentModel.ISupportInitialize)PnlSeparacion).EndInit();
            ((System.ComponentModel.ISupportInitialize)PnlSesion).EndInit();
            PnlSesion.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)PnlSubMenuOpcUsuarios).EndInit();
            PnlSubMenuOpcUsuarios.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)PnlSesion2).EndInit();
            PnlSesion2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)PicUsuario).EndInit();
            ((System.ComponentModel.ISupportInitialize)PnlSuperior).EndInit();
            PnlSuperior.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)PnlContenedor).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Krypton.Toolkit.KryptonPanel PnlMenu;
        private Krypton.Toolkit.KryptonPanel PnlSesion;
        private Krypton.Toolkit.KryptonPanel PnlSeparacion;
        private Krypton.Toolkit.KryptonPanel PnlEspacio;
        private Button BtnDocentes;
        private Krypton.Toolkit.KryptonPanel PnlSubMenuDocentes;
        private Button BtnAgregarDocentes;
        private Button BtnVerDocentes;
        private Button BtnAsignaturas;
        private Krypton.Toolkit.KryptonPanel PnlSubMenuMaterias;
        private Button BtnAsignarMateria;
        private Button BtnVerMateria;
        private Button BtnHorarios;
        private Krypton.Toolkit.KryptonPanel PnlSesion2;
        private PictureBox PicUsuario;
        private Label LblUsuario;
        private Label LblRol;
        private Krypton.Toolkit.KryptonPanel PnlSubMenuOpcUsuarios;
        private Button BtnCerrarSesion;
        private Button BtnCambiarClave;
        private Button BtnCambiarUsuario;
        private Button BtnVerUsuarios;
        private Krypton.Toolkit.KryptonPanel PnlSuperior;
        private Button BtnCerrar;
        private Button BtnMinimizar;
        private Button BtnMaximizar;
        private Krypton.Toolkit.KryptonPanel PnlContenedor;
        private Button BtnInicio;
        private Krypton.Toolkit.KryptonPanel PnlSubMenuHorarios;
        private Button BtnCrearAutomaticamente;
        private Button BtnCrearManualmente;
        private Button BtnAcercade;

    }
}