namespace Presentacion.Views
{
    partial class ModificarUsuario
    {
        /// <summary> 
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de componentes

        /// <summary> 
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            LblClaveActual = new Label();
            PnlSuperior = new Krypton.Toolkit.KryptonPanel();
            BtnVolver = new Button();
            TxtClaveActual = new TextBox();
            ChkMostrarClave = new CheckBox();
            BtnConfirmar = new Krypton.Toolkit.KryptonButton();
            LblNuevoUsuario = new Label();
            TxtNuevoUsuario = new TextBox();
            BtnConfirmarUsuario = new Krypton.Toolkit.KryptonButton();
            ErrValidacion = new ErrorProvider(components);
            LblEstado = new Label();
            ((System.ComponentModel.ISupportInitialize)PnlSuperior).BeginInit();
            PnlSuperior.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ErrValidacion).BeginInit();
            SuspendLayout();
            // 
            // LblClaveActual
            // 
            LblClaveActual.BackColor = Color.Transparent;
            LblClaveActual.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblClaveActual.ForeColor = Color.Black;
            LblClaveActual.Location = new Point(-11, 96);
            LblClaveActual.Name = "LblClaveActual";
            LblClaveActual.Size = new Size(638, 40);
            LblClaveActual.TabIndex = 0;
            LblClaveActual.Text = "Ingrese su contraseña actual:";
            LblClaveActual.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // PnlSuperior
            // 
            PnlSuperior.Controls.Add(BtnVolver);
            PnlSuperior.Dock = DockStyle.Top;
            PnlSuperior.Location = new Point(0, 0);
            PnlSuperior.Name = "PnlSuperior";
            PnlSuperior.Size = new Size(600, 46);
            PnlSuperior.StateCommon.Color1 = Color.FromArgb(1, 0, 138);
            PnlSuperior.StateCommon.Color2 = Color.Blue;
            PnlSuperior.StateCommon.ColorAngle = -100F;
            PnlSuperior.StateCommon.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Dashed;
            PnlSuperior.TabIndex = 1;
            PnlSuperior.MouseDown += PnlSuperior_MouseDown;
            // 
            // BtnVolver
            // 
            BtnVolver.Cursor = Cursors.Hand;
            BtnVolver.Image = Properties.Resources.volver;
            BtnVolver.Location = new Point(556, 8);
            BtnVolver.Name = "BtnVolver";
            BtnVolver.Size = new Size(28, 29);
            BtnVolver.TabIndex = 8;
            BtnVolver.UseVisualStyleBackColor = true;
            BtnVolver.Click += BtnVolver_Click;
            // 
            // TxtClaveActual
            // 
            TxtClaveActual.BackColor = Color.White;
            TxtClaveActual.BorderStyle = BorderStyle.FixedSingle;
            TxtClaveActual.Cursor = Cursors.Hand;
            TxtClaveActual.Location = new Point(169, 177);
            TxtClaveActual.Name = "TxtClaveActual";
            TxtClaveActual.PlaceholderText = "Contraseña actual";
            TxtClaveActual.Size = new Size(264, 31);
            TxtClaveActual.TabIndex = 2;
            TxtClaveActual.UseSystemPasswordChar = true;
            // 
            // ChkMostrarClave
            // 
            ChkMostrarClave.AutoSize = true;
            ChkMostrarClave.Cursor = Cursors.Hand;
            ChkMostrarClave.Font = new Font("Segoe UI", 7F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ChkMostrarClave.ForeColor = Color.Black;
            ChkMostrarClave.Location = new Point(286, 219);
            ChkMostrarClave.Name = "ChkMostrarClave";
            ChkMostrarClave.Size = new Size(155, 23);
            ChkMostrarClave.TabIndex = 10;
            ChkMostrarClave.Text = "Mostrar contraseña";
            ChkMostrarClave.UseMnemonic = false;
            ChkMostrarClave.UseVisualStyleBackColor = true;
            ChkMostrarClave.CheckedChanged += ChkMostrarClave_CheckedChanged;
            // 
            // BtnConfirmar
            // 
            BtnConfirmar.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom1;
            BtnConfirmar.Cursor = Cursors.Hand;
            BtnConfirmar.Location = new Point(215, 321);
            BtnConfirmar.Name = "BtnConfirmar";
            BtnConfirmar.OverrideDefault.Back.Color1 = Color.FromArgb(85, 184, 248);
            BtnConfirmar.OverrideDefault.Back.Color2 = Color.FromArgb(29, 62, 175);
            BtnConfirmar.PaletteMode = Krypton.Toolkit.PaletteMode.ProfessionalSystem;
            BtnConfirmar.Size = new Size(175, 34);
            BtnConfirmar.StateCommon.Back.Color1 = Color.FromArgb(29, 62, 175);
            BtnConfirmar.StateCommon.Back.Color2 = Color.FromArgb(85, 184, 248);
            BtnConfirmar.StateCommon.Back.ColorAngle = -3F;
            BtnConfirmar.StateCommon.Border.GraphicsHint = Krypton.Toolkit.PaletteGraphicsHint.AntiAlias;
            BtnConfirmar.StateCommon.Border.Rounding = 11F;
            BtnConfirmar.StateCommon.Content.ShortText.Color1 = Color.Black;
            BtnConfirmar.StateCommon.Content.ShortText.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnConfirmar.StatePressed.Back.Color1 = Color.Navy;
            BtnConfirmar.StatePressed.Back.Color2 = Color.DodgerBlue;
            BtnConfirmar.TabIndex = 11;
            BtnConfirmar.Values.DropDownArrowColor = Color.Empty;
            BtnConfirmar.Values.Text = "Confirmar";
            BtnConfirmar.Click += BtnConfirmar_Click;
            // 
            // LblNuevoUsuario
            // 
            LblNuevoUsuario.BackColor = Color.Transparent;
            LblNuevoUsuario.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblNuevoUsuario.ForeColor = Color.Black;
            LblNuevoUsuario.Location = new Point(0, 96);
            LblNuevoUsuario.Name = "LblNuevoUsuario";
            LblNuevoUsuario.Size = new Size(600, 40);
            LblNuevoUsuario.TabIndex = 12;
            LblNuevoUsuario.Text = "Ingrese su nuevo nombre de usuario:\r\n";
            LblNuevoUsuario.TextAlign = ContentAlignment.MiddleCenter;
            LblNuevoUsuario.Visible = false;
            // 
            // TxtNuevoUsuario
            // 
            TxtNuevoUsuario.BackColor = Color.White;
            TxtNuevoUsuario.BorderStyle = BorderStyle.FixedSingle;
            TxtNuevoUsuario.Cursor = Cursors.Hand;
            TxtNuevoUsuario.ForeColor = Color.Black;
            TxtNuevoUsuario.Location = new Point(169, 177);
            TxtNuevoUsuario.Name = "TxtNuevoUsuario";
            TxtNuevoUsuario.PlaceholderText = "Nuevo usuario";
            TxtNuevoUsuario.Size = new Size(264, 31);
            TxtNuevoUsuario.TabIndex = 13;
            TxtNuevoUsuario.Text = "1";
            TxtNuevoUsuario.Visible = false;
            // 
            // BtnConfirmarUsuario
            // 
            BtnConfirmarUsuario.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom1;
            BtnConfirmarUsuario.Cursor = Cursors.Hand;
            BtnConfirmarUsuario.Location = new Point(215, 321);
            BtnConfirmarUsuario.Name = "BtnConfirmarUsuario";
            BtnConfirmarUsuario.OverrideDefault.Back.Color1 = Color.FromArgb(85, 184, 248);
            BtnConfirmarUsuario.OverrideDefault.Back.Color2 = Color.FromArgb(29, 62, 175);
            BtnConfirmarUsuario.PaletteMode = Krypton.Toolkit.PaletteMode.ProfessionalSystem;
            BtnConfirmarUsuario.Size = new Size(175, 34);
            BtnConfirmarUsuario.StateCommon.Back.Color1 = Color.FromArgb(29, 62, 175);
            BtnConfirmarUsuario.StateCommon.Back.Color2 = Color.FromArgb(85, 184, 248);
            BtnConfirmarUsuario.StateCommon.Back.ColorAngle = -3F;
            BtnConfirmarUsuario.StateCommon.Border.GraphicsHint = Krypton.Toolkit.PaletteGraphicsHint.AntiAlias;
            BtnConfirmarUsuario.StateCommon.Border.Rounding = 11F;
            BtnConfirmarUsuario.StateCommon.Content.ShortText.Color1 = Color.Black;
            BtnConfirmarUsuario.StateCommon.Content.ShortText.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnConfirmarUsuario.StatePressed.Back.Color1 = Color.Navy;
            BtnConfirmarUsuario.StatePressed.Back.Color2 = Color.DodgerBlue;
            BtnConfirmarUsuario.TabIndex = 14;
            BtnConfirmarUsuario.Values.DropDownArrowColor = Color.Empty;
            BtnConfirmarUsuario.Values.Text = "Confirmar";
            BtnConfirmarUsuario.Visible = false;
            BtnConfirmarUsuario.Click += BtnConfirmarUsuario_Click;
            // 
            // ErrValidacion
            // 
            ErrValidacion.ContainerControl = this;
            // 
            // LblEstado
            // 
            LblEstado.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblEstado.Location = new Point(3, 270);
            LblEstado.Name = "LblEstado";
            LblEstado.Size = new Size(600, 32);
            LblEstado.TabIndex = 15;
            LblEstado.Text = "label1";
            LblEstado.TextAlign = ContentAlignment.MiddleCenter;
            LblEstado.Visible = false;
            // 
            // ModificarUsuario
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(LblEstado);
            Controls.Add(BtnConfirmarUsuario);
            Controls.Add(TxtNuevoUsuario);
            Controls.Add(LblNuevoUsuario);
            Controls.Add(BtnConfirmar);
            Controls.Add(ChkMostrarClave);
            Controls.Add(TxtClaveActual);
            Controls.Add(PnlSuperior);
            Controls.Add(LblClaveActual);
            Name = "ModificarUsuario";
            Size = new Size(600, 400);
            ((System.ComponentModel.ISupportInitialize)PnlSuperior).EndInit();
            PnlSuperior.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)ErrValidacion).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LblClaveActual;
        private Krypton.Toolkit.KryptonPanel PnlSuperior;
        private TextBox TxtClaveActual;
        private CheckBox ChkMostrarClave;
        private Krypton.Toolkit.KryptonButton BtnConfirmar;
        private Label LblNuevoUsuario;
        private TextBox TxtNuevoUsuario;
        private Krypton.Toolkit.KryptonButton BtnConfirmarUsuario;
        private ErrorProvider ErrValidacion;
        private Button BtnVolver;
        private Label LblEstado;
    }
}
