namespace Presentacion.Views
{
    partial class RecuperarClaves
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
            PnlNombreDelLogo = new Panel();
            BtnVolver = new Button();
            PicBorde = new PictureBox();
            PnlPrincipal = new Panel();
            LblEstado = new Label();
            ChkMostrarClave = new CheckBox();
            LblPregunta3 = new Label();
            LblPregunta1 = new Label();
            LblPregunta2 = new Label();
            TxtRespuesta3 = new TextBox();
            TxtRespuesta2 = new TextBox();
            TxtRespuesta1 = new TextBox();
            KbtnConfirmar = new Krypton.Toolkit.KryptonButton();
            LblNota = new Label();
            PicIcono = new PictureBox();
            LblTitulo = new Label();
            ErrRecuperarClave = new ErrorProvider(components);
            PnlNombreDelLogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)PicBorde).BeginInit();
            PnlPrincipal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)PicIcono).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ErrRecuperarClave).BeginInit();
            SuspendLayout();
            // 
            // PnlNombreDelLogo
            // 
            PnlNombreDelLogo.Controls.Add(BtnVolver);
            PnlNombreDelLogo.Controls.Add(PicBorde);
            PnlNombreDelLogo.Dock = DockStyle.Top;
            PnlNombreDelLogo.Location = new Point(0, 0);
            PnlNombreDelLogo.Name = "PnlNombreDelLogo";
            PnlNombreDelLogo.Size = new Size(600, 46);
            PnlNombreDelLogo.TabIndex = 0;
            // 
            // BtnVolver
            // 
            BtnVolver.Cursor = Cursors.Hand;
            BtnVolver.Image = Properties.Resources.volver;
            BtnVolver.Location = new Point(563, 8);
            BtnVolver.Name = "BtnVolver";
            BtnVolver.Size = new Size(25, 25);
            BtnVolver.TabIndex = 7;
            BtnVolver.UseVisualStyleBackColor = true;
            BtnVolver.Click += BtnVolver_Click;
            // 
            // PicBorde
            // 
            PicBorde.Image = Properties.Resources.fondodegradado;
            PicBorde.Location = new Point(0, 0);
            PicBorde.Name = "PicBorde";
            PicBorde.Size = new Size(600, 46);
            PicBorde.TabIndex = 0;
            PicBorde.TabStop = false;
            PicBorde.MouseDown += PicNombreyLogo_MouseDown;
            // 
            // PnlPrincipal
            // 
            PnlPrincipal.Controls.Add(LblEstado);
            PnlPrincipal.Controls.Add(ChkMostrarClave);
            PnlPrincipal.Controls.Add(LblPregunta3);
            PnlPrincipal.Controls.Add(LblPregunta1);
            PnlPrincipal.Controls.Add(LblPregunta2);
            PnlPrincipal.Controls.Add(TxtRespuesta3);
            PnlPrincipal.Controls.Add(TxtRespuesta2);
            PnlPrincipal.Controls.Add(TxtRespuesta1);
            PnlPrincipal.Controls.Add(KbtnConfirmar);
            PnlPrincipal.Controls.Add(LblNota);
            PnlPrincipal.Controls.Add(PicIcono);
            PnlPrincipal.Controls.Add(LblTitulo);
            PnlPrincipal.Location = new Point(0, 46);
            PnlPrincipal.Name = "PnlPrincipal";
            PnlPrincipal.Size = new Size(600, 650);
            PnlPrincipal.TabIndex = 1;
            PnlPrincipal.MouseDown += PnlPrincipal_MouseDown;
            // 
            // LblEstado
            // 
            LblEstado.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            LblEstado.Location = new Point(78, 453);
            LblEstado.Name = "LblEstado";
            LblEstado.Size = new Size(456, 57);
            LblEstado.TabIndex = 21;
            LblEstado.Text = "label1";
            LblEstado.TextAlign = ContentAlignment.MiddleCenter;
            LblEstado.Visible = false;
            // 
            // ChkMostrarClave
            // 
            ChkMostrarClave.AutoSize = true;
            ChkMostrarClave.Cursor = Cursors.Hand;
            ChkMostrarClave.Font = new Font("Segoe UI", 8F);
            ChkMostrarClave.Location = new Point(385, 427);
            ChkMostrarClave.Name = "ChkMostrarClave";
            ChkMostrarClave.Size = new Size(169, 25);
            ChkMostrarClave.TabIndex = 20;
            ChkMostrarClave.Text = "Mostrar respuestas";
            ChkMostrarClave.UseMnemonic = false;
            ChkMostrarClave.UseVisualStyleBackColor = true;
            ChkMostrarClave.CheckedChanged += ChkMostrarClave_CheckedChanged;
            // 
            // LblPregunta3
            // 
            LblPregunta3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblPregunta3.ForeColor = Color.DarkBlue;
            LblPregunta3.Location = new Point(58, 379);
            LblPregunta3.Name = "LblPregunta3";
            LblPregunta3.Size = new Size(280, 38);
            LblPregunta3.TabIndex = 19;
            LblPregunta3.Text = "Nombre de mi primera mascota\r\n";
            LblPregunta3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // LblPregunta1
            // 
            LblPregunta1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblPregunta1.ForeColor = Color.DarkBlue;
            LblPregunta1.Location = new Point(57, 200);
            LblPregunta1.Name = "LblPregunta1";
            LblPregunta1.Size = new Size(252, 38);
            LblPregunta1.TabIndex = 18;
            LblPregunta1.Text = "¿Cúal es mi postre favorito?";
            LblPregunta1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // LblPregunta2
            // 
            LblPregunta2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblPregunta2.ForeColor = Color.DarkBlue;
            LblPregunta2.Location = new Point(55, 287);
            LblPregunta2.Name = "LblPregunta2";
            LblPregunta2.Size = new Size(261, 38);
            LblPregunta2.TabIndex = 17;
            LblPregunta2.Text = "¿A dónde me gustaría viajar?";
            LblPregunta2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // TxtRespuesta3
            // 
            TxtRespuesta3.BorderStyle = BorderStyle.FixedSingle;
            TxtRespuesta3.Cursor = Cursors.Hand;
            TxtRespuesta3.Location = new Point(350, 379);
            TxtRespuesta3.Name = "TxtRespuesta3";
            TxtRespuesta3.PlaceholderText = "Respuesta 3";
            TxtRespuesta3.Size = new Size(184, 31);
            TxtRespuesta3.TabIndex = 12;
            TxtRespuesta3.UseSystemPasswordChar = true;
            // 
            // TxtRespuesta2
            // 
            TxtRespuesta2.BorderStyle = BorderStyle.FixedSingle;
            TxtRespuesta2.Cursor = Cursors.Hand;
            TxtRespuesta2.Location = new Point(350, 294);
            TxtRespuesta2.Name = "TxtRespuesta2";
            TxtRespuesta2.PlaceholderText = "Respuesta 2";
            TxtRespuesta2.Size = new Size(184, 31);
            TxtRespuesta2.TabIndex = 11;
            TxtRespuesta2.UseSystemPasswordChar = true;
            // 
            // TxtRespuesta1
            // 
            TxtRespuesta1.BorderStyle = BorderStyle.FixedSingle;
            TxtRespuesta1.Cursor = Cursors.Hand;
            TxtRespuesta1.Location = new Point(350, 205);
            TxtRespuesta1.Name = "TxtRespuesta1";
            TxtRespuesta1.PlaceholderText = "Respuesta 1";
            TxtRespuesta1.Size = new Size(184, 31);
            TxtRespuesta1.TabIndex = 9;
            TxtRespuesta1.UseSystemPasswordChar = true;
            // 
            // KbtnConfirmar
            // 
            KbtnConfirmar.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom1;
            KbtnConfirmar.Cursor = Cursors.Hand;
            KbtnConfirmar.Location = new Point(228, 531);
            KbtnConfirmar.Name = "KbtnConfirmar";
            KbtnConfirmar.OverrideDefault.Back.Color1 = Color.FromArgb(85, 184, 248);
            KbtnConfirmar.OverrideDefault.Back.Color2 = Color.FromArgb(29, 62, 175);
            KbtnConfirmar.PaletteMode = Krypton.Toolkit.PaletteMode.ProfessionalSystem;
            KbtnConfirmar.Size = new Size(154, 34);
            KbtnConfirmar.StateCommon.Back.Color1 = Color.FromArgb(29, 62, 175);
            KbtnConfirmar.StateCommon.Back.Color2 = Color.FromArgb(85, 184, 248);
            KbtnConfirmar.StateCommon.Back.ColorAngle = -3F;
            KbtnConfirmar.StateCommon.Border.GraphicsHint = Krypton.Toolkit.PaletteGraphicsHint.AntiAlias;
            KbtnConfirmar.StateCommon.Border.Rounding = 11F;
            KbtnConfirmar.StateCommon.Content.ShortText.Color1 = Color.Black;
            KbtnConfirmar.StateCommon.Content.ShortText.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            KbtnConfirmar.StatePressed.Back.Color1 = Color.Navy;
            KbtnConfirmar.StatePressed.Back.Color2 = Color.DodgerBlue;
            KbtnConfirmar.TabIndex = 7;
            KbtnConfirmar.Values.DropDownArrowColor = Color.Empty;
            KbtnConfirmar.Values.Text = "Confirmar";
            KbtnConfirmar.Click += KbtnConfirmar_Click;
            // 
            // LblNota
            // 
            LblNota.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LblNota.ForeColor = Color.DarkBlue;
            LblNota.Location = new Point(44, 104);
            LblNota.Name = "LblNota";
            LblNota.Size = new Size(508, 63);
            LblNota.TabIndex = 3;
            LblNota.Text = "Para verificar tu identidad y proteger tu cuenta, por favor responde las siguientes preguntas de seguridad. Esta medida de seguridad nos ayuda a garantizar que solo tú puedas acceder a tu cuenta.";
            // 
            // PicIcono
            // 
            PicIcono.Image = Properties.Resources.clave_de_usuario;
            PicIcono.Location = new Point(78, 19);
            PicIcono.Name = "PicIcono";
            PicIcono.Size = new Size(65, 65);
            PicIcono.TabIndex = 2;
            PicIcono.TabStop = false;
            // 
            // LblTitulo
            // 
            LblTitulo.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblTitulo.Location = new Point(163, 23);
            LblTitulo.Name = "LblTitulo";
            LblTitulo.Size = new Size(292, 38);
            LblTitulo.TabIndex = 0;
            LblTitulo.Text = "Restablecer Contraseña";
            LblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ErrRecuperarClave
            // 
            ErrRecuperarClave.ContainerControl = this;
            // 
            // RecuperarClaves
            // 
            AcceptButton = KbtnConfirmar;
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.White;
            ClientSize = new Size(600, 650);
            Controls.Add(PnlPrincipal);
            Controls.Add(PnlNombreDelLogo);
            FormBorderStyle = FormBorderStyle.None;
            Name = "RecuperarClaves";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RecuperarClaves";
            PnlNombreDelLogo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)PicBorde).EndInit();
            PnlPrincipal.ResumeLayout(false);
            PnlPrincipal.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)PicIcono).EndInit();
            ((System.ComponentModel.ISupportInitialize)ErrRecuperarClave).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel PnlNombreDelLogo;
        private PictureBox PicBorde;
        private Panel PnlPrincipal;
        private Label LblTitulo;
        private PictureBox PicIcono;
        private Label LblNota;
        private Krypton.Toolkit.KryptonButton KbtnConfirmar;
        private TextBox TxtRespuesta1;
        private TextBox TxtRespuesta2;
        private TextBox TxtRespuesta3;
        private Button BtnVolver;
        private ErrorProvider ErrRecuperarClave;
        private Label LblPregunta2;
        private Label LblPregunta3;
        private Label LblPregunta1;
        private CheckBox ChkMostrarClave;
        private Label LblEstado;
    }
}