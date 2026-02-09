namespace Presentacion.Views
{
    partial class Login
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            BtnCerrar = new Button();
            PnlPrincipal = new Panel();
            LblEstado = new Label();
            lblProbarConexion = new Label();
            LnkOlvidoClave = new LinkLabel();
            KbtnIniciarSesion = new Krypton.Toolkit.KryptonButton();
            ChkMostrarClave = new CheckBox();
            LblTitulo = new Label();
            PicUsuario = new PictureBox();
            PicClave = new PictureBox();
            TxtClave = new TextBox();
            TxtUsuario = new TextBox();
            PnlLineaContrasena = new Panel();
            PnlLineaUsuario = new Panel();
            PicImagenPrincipal = new PictureBox();
            errLogin = new ErrorProvider(components);
            PnlPrincipal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)PicUsuario).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PicClave).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PicImagenPrincipal).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errLogin).BeginInit();
            SuspendLayout();
            // 
            // BtnCerrar
            // 
            BtnCerrar.BackColor = Color.Transparent;
            BtnCerrar.BackgroundImage = Properties.Resources.bck_BtnCerrar;
            BtnCerrar.BackgroundImageLayout = ImageLayout.Stretch;
            BtnCerrar.Cursor = Cursors.Hand;
            BtnCerrar.FlatAppearance.BorderSize = 0;
            BtnCerrar.FlatAppearance.MouseDownBackColor = Color.Transparent;
            BtnCerrar.FlatAppearance.MouseOverBackColor = Color.Transparent;
            BtnCerrar.FlatStyle = FlatStyle.Flat;
            BtnCerrar.Image = Properties.Resources.circulo_cruzado__1_;
            BtnCerrar.Location = new Point(574, 0);
            BtnCerrar.Name = "BtnCerrar";
            BtnCerrar.Size = new Size(25, 25);
            BtnCerrar.TabIndex = 13;
            BtnCerrar.UseVisualStyleBackColor = true;
            BtnCerrar.Click += BtnCerrar_Click;
            // 
            // PnlPrincipal
            // 
            PnlPrincipal.BackColor = Color.White;
            PnlPrincipal.Controls.Add(LblEstado);
            PnlPrincipal.Controls.Add(lblProbarConexion);
            PnlPrincipal.Controls.Add(LnkOlvidoClave);
            PnlPrincipal.Controls.Add(KbtnIniciarSesion);
            PnlPrincipal.Controls.Add(ChkMostrarClave);
            PnlPrincipal.Controls.Add(LblTitulo);
            PnlPrincipal.Controls.Add(PicUsuario);
            PnlPrincipal.Controls.Add(PicClave);
            PnlPrincipal.Controls.Add(TxtClave);
            PnlPrincipal.Controls.Add(TxtUsuario);
            PnlPrincipal.Controls.Add(PnlLineaContrasena);
            PnlPrincipal.Controls.Add(PnlLineaUsuario);
            PnlPrincipal.Font = new Font("Microsoft Sans Serif", 8.25F);
            PnlPrincipal.Location = new Point(131, 39);
            PnlPrincipal.Name = "PnlPrincipal";
            PnlPrincipal.Size = new Size(347, 426);
            PnlPrincipal.TabIndex = 0;
            PnlPrincipal.MouseDown += PnlPrincipal_MouseDown;
            // 
            // LblEstado
            // 
            LblEstado.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblEstado.Location = new Point(0, 236);
            LblEstado.Name = "LblEstado";
            LblEstado.Size = new Size(347, 38);
            LblEstado.TabIndex = 14;
            LblEstado.Text = "label1";
            LblEstado.TextAlign = ContentAlignment.MiddleCenter;
            LblEstado.Visible = false;
            // 
            // lblProbarConexion
            // 
            lblProbarConexion.AutoSize = true;
            lblProbarConexion.Location = new Point(16, 14);
            lblProbarConexion.Name = "lblProbarConexion";
            lblProbarConexion.Size = new Size(113, 17);
            lblProbarConexion.TabIndex = 21;
            lblProbarConexion.Text = "Probar Conexión";
            lblProbarConexion.Visible = false;
            lblProbarConexion.Click += lblProbarConexion_Click;
            // 
            // LnkOlvidoClave
            // 
            LnkOlvidoClave.ActiveLinkColor = Color.Red;
            LnkOlvidoClave.Cursor = Cursors.Hand;
            LnkOlvidoClave.Font = new Font("Segoe UI", 7F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LnkOlvidoClave.LinkColor = Color.FromArgb(1, 0, 138);
            LnkOlvidoClave.Location = new Point(0, 337);
            LnkOlvidoClave.Name = "LnkOlvidoClave";
            LnkOlvidoClave.Size = new Size(347, 26);
            LnkOlvidoClave.TabIndex = 11;
            LnkOlvidoClave.TabStop = true;
            LnkOlvidoClave.Text = "¿Olvidó su contraseña?";
            LnkOlvidoClave.TextAlign = ContentAlignment.MiddleCenter;
            LnkOlvidoClave.LinkClicked += LnkOlvidoClave_LinkClicked;
            // 
            // KbtnIniciarSesion
            // 
            KbtnIniciarSesion.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom1;
            KbtnIniciarSesion.Cursor = Cursors.Hand;
            KbtnIniciarSesion.Location = new Point(73, 293);
            KbtnIniciarSesion.Name = "KbtnIniciarSesion";
            KbtnIniciarSesion.OverrideDefault.Back.Color1 = Color.FromArgb(85, 184, 248);
            KbtnIniciarSesion.OverrideDefault.Back.Color2 = Color.FromArgb(29, 62, 175);
            KbtnIniciarSesion.PaletteMode = Krypton.Toolkit.PaletteMode.ProfessionalSystem;
            KbtnIniciarSesion.Size = new Size(200, 34);
            KbtnIniciarSesion.StateCommon.Back.Color1 = Color.FromArgb(29, 62, 175);
            KbtnIniciarSesion.StateCommon.Back.Color2 = Color.FromArgb(85, 184, 248);
            KbtnIniciarSesion.StateCommon.Back.ColorAngle = -3F;
            KbtnIniciarSesion.StateCommon.Border.GraphicsHint = Krypton.Toolkit.PaletteGraphicsHint.AntiAlias;
            KbtnIniciarSesion.StateCommon.Border.Rounding = 11F;
            KbtnIniciarSesion.StateCommon.Content.ShortText.Color1 = Color.Black;
            KbtnIniciarSesion.StateCommon.Content.ShortText.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            KbtnIniciarSesion.StatePressed.Back.Color1 = Color.Navy;
            KbtnIniciarSesion.StatePressed.Back.Color2 = Color.DodgerBlue;
            KbtnIniciarSesion.TabIndex = 10;
            KbtnIniciarSesion.Values.DropDownArrowColor = Color.Empty;
            KbtnIniciarSesion.Values.Text = "Iniciar Sesión";
            KbtnIniciarSesion.Click += KbtnIniciarSesion_Click;
            // 
            // ChkMostrarClave
            // 
            ChkMostrarClave.AutoSize = true;
            ChkMostrarClave.Cursor = Cursors.Hand;
            ChkMostrarClave.Font = new Font("Segoe UI", 7F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ChkMostrarClave.Location = new Point(118, 196);
            ChkMostrarClave.Name = "ChkMostrarClave";
            ChkMostrarClave.Size = new Size(131, 19);
            ChkMostrarClave.TabIndex = 9;
            ChkMostrarClave.Text = "Mostrar contraseña";
            ChkMostrarClave.UseMnemonic = false;
            ChkMostrarClave.UseVisualStyleBackColor = true;
            ChkMostrarClave.CheckedChanged += ChkMostrarClave_CheckedChanged;
            // 
            // LblTitulo
            // 
            LblTitulo.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblTitulo.ForeColor = Color.Black;
            LblTitulo.Location = new Point(0, 22);
            LblTitulo.Name = "LblTitulo";
            LblTitulo.Size = new Size(347, 38);
            LblTitulo.TabIndex = 2;
            LblTitulo.Text = "Login";
            LblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // PicUsuario
            // 
            PicUsuario.Image = Properties.Resources.usuario;
            PicUsuario.Location = new Point(67, 90);
            PicUsuario.Name = "PicUsuario";
            PicUsuario.Size = new Size(17, 17);
            PicUsuario.TabIndex = 3;
            PicUsuario.TabStop = false;
            // 
            // PicClave
            // 
            PicClave.Image = Properties.Resources.clave;
            PicClave.Location = new Point(67, 157);
            PicClave.Name = "PicClave";
            PicClave.Size = new Size(17, 17);
            PicClave.TabIndex = 4;
            PicClave.TabStop = false;
            // 
            // TxtClave
            // 
            TxtClave.BorderStyle = BorderStyle.None;
            TxtClave.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TxtClave.Location = new Point(90, 147);
            TxtClave.Name = "TxtClave";
            TxtClave.PlaceholderText = "Contraseña";
            TxtClave.Size = new Size(177, 23);
            TxtClave.TabIndex = 20;
            TxtClave.UseSystemPasswordChar = true;
            // 
            // TxtUsuario
            // 
            TxtUsuario.BorderStyle = BorderStyle.None;
            TxtUsuario.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TxtUsuario.Location = new Point(90, 80);
            TxtUsuario.Name = "TxtUsuario";
            TxtUsuario.PlaceholderText = "Usuario";
            TxtUsuario.Size = new Size(177, 23);
            TxtUsuario.TabIndex = 19;
            // 
            // PnlLineaContrasena
            // 
            PnlLineaContrasena.BackColor = Color.FromArgb(1, 0, 138);
            PnlLineaContrasena.Location = new Point(67, 176);
            PnlLineaContrasena.Name = "PnlLineaContrasena";
            PnlLineaContrasena.Size = new Size(200, 1);
            PnlLineaContrasena.TabIndex = 6;
            // 
            // PnlLineaUsuario
            // 
            PnlLineaUsuario.BackColor = Color.FromArgb(1, 0, 138);
            PnlLineaUsuario.Location = new Point(67, 109);
            PnlLineaUsuario.Name = "PnlLineaUsuario";
            PnlLineaUsuario.Size = new Size(200, 1);
            PnlLineaUsuario.TabIndex = 5;
            // 
            // PicImagenPrincipal
            // 
            PicImagenPrincipal.BackColor = Color.Transparent;
            PicImagenPrincipal.Dock = DockStyle.Fill;
            PicImagenPrincipal.Image = Properties.Resources.Pink_and_Yellow_Beautiful_Elegant_Feminine_Butterfly_Gradient_Desktop_Wallpaper;
            PicImagenPrincipal.Location = new Point(0, 0);
            PicImagenPrincipal.Name = "PicImagenPrincipal";
            PicImagenPrincipal.Size = new Size(600, 500);
            PicImagenPrincipal.SizeMode = PictureBoxSizeMode.StretchImage;
            PicImagenPrincipal.TabIndex = 1;
            PicImagenPrincipal.TabStop = false;
            PicImagenPrincipal.MouseDown += PicImagenPrincipal_MouseDown1;
            // 
            // errLogin
            // 
            errLogin.ContainerControl = this;
            // 
            // Login
            // 
            AcceptButton = KbtnIniciarSesion;
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(600, 500);
            Controls.Add(BtnCerrar);
            Controls.Add(PnlPrincipal);
            Controls.Add(PicImagenPrincipal);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            PnlPrincipal.ResumeLayout(false);
            PnlPrincipal.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)PicUsuario).EndInit();
            ((System.ComponentModel.ISupportInitialize)PicClave).EndInit();
            ((System.ComponentModel.ISupportInitialize)PicImagenPrincipal).EndInit();
            ((System.ComponentModel.ISupportInitialize)errLogin).EndInit();
            ResumeLayout(false);
        }

        #endregion


        private Panel PnlPrincipal;
        private Panel PnlLineaUsuario;
        private Panel PnlLineaContrasena;
        private TextBox TxtClave;
        private TextBox TxtUsuario;
        private PictureBox PicClave;
        private PictureBox PicUsuario;
        private Label LblTitulo;
        private CheckBox ChkMostrarClave;
        private Krypton.Toolkit.KryptonButton KbtnIniciarSesion;
        private Button BtnCerrar;
        private LinkLabel LnkOlvidoClave;
        private PictureBox PicImagenPrincipal;
        private ErrorProvider errLogin;
        private Label lblProbarConexion;
        private Label LblEstado;
    }
}