namespace Presentacion.Views
{
    partial class CambiarClave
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CambiarClave));
            PicBordeAzul = new PictureBox();
            PnlGrande = new Panel();
            LblEstado = new Label();
            KbtnConfirmar = new Krypton.Toolkit.KryptonButton();
            PicOcultarClaveNueva2 = new PictureBox();
            PicOcultarClaveNueva = new PictureBox();
            PicMostrarClaveNueva = new PictureBox();
            TxtRepetirClaveNueva = new TextBox();
            LblRepetirClaveNueva = new Label();
            TxtClaveNueva = new TextBox();
            LblClaveNueva = new Label();
            PicCandado = new PictureBox();
            LblCambiarClave = new Label();
            PicMostrarClaveNueva2 = new PictureBox();
            BtnParaVolver = new Button();
            ErrCambiarClave = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)PicBordeAzul).BeginInit();
            PnlGrande.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)PicOcultarClaveNueva2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PicOcultarClaveNueva).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PicMostrarClaveNueva).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PicCandado).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PicMostrarClaveNueva2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ErrCambiarClave).BeginInit();
            SuspendLayout();
            // 
            // PicBordeAzul
            // 
            PicBordeAzul.Image = Properties.Resources.fondodegradado;
            PicBordeAzul.Location = new Point(-1, -1);
            PicBordeAzul.Name = "PicBordeAzul";
            PicBordeAzul.Size = new Size(602, 46);
            PicBordeAzul.TabIndex = 1;
            PicBordeAzul.TabStop = false;
            PicBordeAzul.MouseDown += PicBordeAzul_MouseDown;
            // 
            // PnlGrande
            // 
            PnlGrande.Controls.Add(LblEstado);
            PnlGrande.Controls.Add(KbtnConfirmar);
            PnlGrande.Controls.Add(PicOcultarClaveNueva2);
            PnlGrande.Controls.Add(PicOcultarClaveNueva);
            PnlGrande.Controls.Add(PicMostrarClaveNueva);
            PnlGrande.Controls.Add(TxtRepetirClaveNueva);
            PnlGrande.Controls.Add(LblRepetirClaveNueva);
            PnlGrande.Controls.Add(TxtClaveNueva);
            PnlGrande.Controls.Add(LblClaveNueva);
            PnlGrande.Controls.Add(PicCandado);
            PnlGrande.Controls.Add(LblCambiarClave);
            PnlGrande.Controls.Add(PicMostrarClaveNueva2);
            PnlGrande.Location = new Point(-1, 45);
            PnlGrande.Name = "PnlGrande";
            PnlGrande.Size = new Size(602, 604);
            PnlGrande.TabIndex = 2;
            // 
            // LblEstado
            // 
            LblEstado.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            LblEstado.Location = new Point(193, 408);
            LblEstado.Name = "LblEstado";
            LblEstado.Size = new Size(230, 57);
            LblEstado.TabIndex = 31;
            LblEstado.Text = "label1";
            LblEstado.TextAlign = ContentAlignment.MiddleCenter;
            LblEstado.Visible = false;
            // 
            // KbtnConfirmar
            // 
            KbtnConfirmar.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom1;
            KbtnConfirmar.Cursor = Cursors.Hand;
            KbtnConfirmar.Location = new Point(230, 502);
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
            KbtnConfirmar.TabIndex = 30;
            KbtnConfirmar.Values.DropDownArrowColor = Color.Empty;
            KbtnConfirmar.Values.Text = "Confirmar";
            KbtnConfirmar.Click += KbtnConfirmar_Click;
            // 
            // PicOcultarClaveNueva2
            // 
            PicOcultarClaveNueva2.Cursor = Cursors.Hand;
            PicOcultarClaveNueva2.Image = (Image)resources.GetObject("PicOcultarClaveNueva2.Image");
            PicOcultarClaveNueva2.Location = new Point(368, 295);
            PicOcultarClaveNueva2.Name = "PicOcultarClaveNueva2";
            PicOcultarClaveNueva2.Size = new Size(25, 25);
            PicOcultarClaveNueva2.TabIndex = 29;
            PicOcultarClaveNueva2.TabStop = false;
            PicOcultarClaveNueva2.Click += PicOcultarClaveNueva2_Click;
            // 
            // PicOcultarClaveNueva
            // 
            PicOcultarClaveNueva.Cursor = Cursors.Hand;
            PicOcultarClaveNueva.Image = (Image)resources.GetObject("PicOcultarClaveNueva.Image");
            PicOcultarClaveNueva.Location = new Point(359, 172);
            PicOcultarClaveNueva.Name = "PicOcultarClaveNueva";
            PicOcultarClaveNueva.Size = new Size(25, 25);
            PicOcultarClaveNueva.TabIndex = 27;
            PicOcultarClaveNueva.TabStop = false;
            PicOcultarClaveNueva.Click += PicOcultarClaveNueva_Click;
            // 
            // PicMostrarClaveNueva
            // 
            PicMostrarClaveNueva.Cursor = Cursors.Hand;
            PicMostrarClaveNueva.Image = Properties.Resources.mostrarclave;
            PicMostrarClaveNueva.Location = new Point(359, 172);
            PicMostrarClaveNueva.Name = "PicMostrarClaveNueva";
            PicMostrarClaveNueva.Size = new Size(25, 25);
            PicMostrarClaveNueva.TabIndex = 26;
            PicMostrarClaveNueva.TabStop = false;
            PicMostrarClaveNueva.Click += PicMostrarClaveNueva_Click;
            // 
            // TxtRepetirClaveNueva
            // 
            TxtRepetirClaveNueva.BorderStyle = BorderStyle.FixedSingle;
            TxtRepetirClaveNueva.Cursor = Cursors.Hand;
            TxtRepetirClaveNueva.Location = new Point(193, 333);
            TxtRepetirClaveNueva.Name = "TxtRepetirClaveNueva";
            TxtRepetirClaveNueva.PlaceholderText = " Repetir contraseña";
            TxtRepetirClaveNueva.Size = new Size(230, 31);
            TxtRepetirClaveNueva.TabIndex = 25;
            TxtRepetirClaveNueva.UseSystemPasswordChar = true;
            // 
            // LblRepetirClaveNueva
            // 
            LblRepetirClaveNueva.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblRepetirClaveNueva.ForeColor = Color.FromArgb(1, 0, 138);
            LblRepetirClaveNueva.Location = new Point(187, 286);
            LblRepetirClaveNueva.Name = "LblRepetirClaveNueva";
            LblRepetirClaveNueva.Size = new Size(180, 38);
            LblRepetirClaveNueva.TabIndex = 24;
            LblRepetirClaveNueva.Text = "Repetir Contraseña";
            LblRepetirClaveNueva.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // TxtClaveNueva
            // 
            TxtClaveNueva.BorderStyle = BorderStyle.FixedSingle;
            TxtClaveNueva.Cursor = Cursors.Hand;
            TxtClaveNueva.Location = new Point(193, 209);
            TxtClaveNueva.Name = "TxtClaveNueva";
            TxtClaveNueva.PlaceholderText = " Contraseña";
            TxtClaveNueva.Size = new Size(230, 31);
            TxtClaveNueva.TabIndex = 23;
            TxtClaveNueva.UseSystemPasswordChar = true;
            // 
            // LblClaveNueva
            // 
            LblClaveNueva.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblClaveNueva.ForeColor = Color.FromArgb(1, 0, 138);
            LblClaveNueva.Location = new Point(184, 162);
            LblClaveNueva.Name = "LblClaveNueva";
            LblClaveNueva.Size = new Size(179, 38);
            LblClaveNueva.TabIndex = 5;
            LblClaveNueva.Text = "Nueva Contraseña";
            LblClaveNueva.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // PicCandado
            // 
            PicCandado.Image = Properties.Resources.ClaveGrande;
            PicCandado.Location = new Point(90, 54);
            PicCandado.Name = "PicCandado";
            PicCandado.Size = new Size(65, 65);
            PicCandado.TabIndex = 2;
            PicCandado.TabStop = false;
            // 
            // LblCambiarClave
            // 
            LblCambiarClave.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblCambiarClave.Location = new Point(174, 64);
            LblCambiarClave.Name = "LblCambiarClave";
            LblCambiarClave.Size = new Size(256, 38);
            LblCambiarClave.TabIndex = 1;
            LblCambiarClave.Text = "Cambiar Contraseña";
            LblCambiarClave.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // PicMostrarClaveNueva2
            // 
            PicMostrarClaveNueva2.Cursor = Cursors.Hand;
            PicMostrarClaveNueva2.Image = Properties.Resources.mostrarclave;
            PicMostrarClaveNueva2.Location = new Point(368, 295);
            PicMostrarClaveNueva2.Name = "PicMostrarClaveNueva2";
            PicMostrarClaveNueva2.Size = new Size(25, 25);
            PicMostrarClaveNueva2.TabIndex = 28;
            PicMostrarClaveNueva2.TabStop = false;
            PicMostrarClaveNueva2.Click += PicMostrarClaveNueva2_Click;
            // 
            // BtnParaVolver
            // 
            BtnParaVolver.Cursor = Cursors.Hand;
            BtnParaVolver.Image = Properties.Resources.volver;
            BtnParaVolver.Location = new Point(560, 11);
            BtnParaVolver.Name = "BtnParaVolver";
            BtnParaVolver.Size = new Size(25, 25);
            BtnParaVolver.TabIndex = 10;
            BtnParaVolver.UseVisualStyleBackColor = true;
            BtnParaVolver.Click += BtnParaVolver_Click;
            // 
            // ErrCambiarClave
            // 
            ErrCambiarClave.ContainerControl = this;
            // 
            // CambiarClave
            // 
            AcceptButton = KbtnConfirmar;
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.White;
            ClientSize = new Size(600, 650);
            Controls.Add(BtnParaVolver);
            Controls.Add(PnlGrande);
            Controls.Add(PicBordeAzul);
            FormBorderStyle = FormBorderStyle.None;
            Name = "CambiarClave";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CambiarClave";
            MouseDown += CambiarClave_MouseDown;
            ((System.ComponentModel.ISupportInitialize)PicBordeAzul).EndInit();
            PnlGrande.ResumeLayout(false);
            PnlGrande.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)PicOcultarClaveNueva2).EndInit();
            ((System.ComponentModel.ISupportInitialize)PicOcultarClaveNueva).EndInit();
            ((System.ComponentModel.ISupportInitialize)PicMostrarClaveNueva).EndInit();
            ((System.ComponentModel.ISupportInitialize)PicCandado).EndInit();
            ((System.ComponentModel.ISupportInitialize)PicMostrarClaveNueva2).EndInit();
            ((System.ComponentModel.ISupportInitialize)ErrCambiarClave).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox PicBordeAzul;
        private Panel PnlGrande;
        private Button BtnParaVolver;
        private Label LblCambiarClave;
        private PictureBox PicCandado;
        private Label LblClaveNueva;
        private TextBox TxtClaveNueva;
        private Label LblRepetirClaveNueva;
        private TextBox TxtRepetirClaveNueva;
        private PictureBox PicMostrarClaveNueva;
        private PictureBox PicOcultarClaveNueva;
        private PictureBox PicMostrarClaveNueva2;
        private PictureBox PicOcultarClaveNueva2;
        private Krypton.Toolkit.KryptonButton KbtnConfirmar;
        private ErrorProvider ErrCambiarClave;
        private Label LblEstado;
    }
}