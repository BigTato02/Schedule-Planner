namespace Presentacion.Views
{
    partial class ModificarClave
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
            PnlSuperior = new Krypton.Toolkit.KryptonPanel();
            BtnVolver = new Button();
            LblClaveActual = new Label();
            TxtClaveActual = new TextBox();
            BtnConfirmarClaveActual = new Krypton.Toolkit.KryptonButton();
            ChkMostrarClave = new CheckBox();
            LblClaveNueva = new Label();
            TxtClaveNueva = new TextBox();
            ChkMostrarClaveNueva = new CheckBox();
            BtnConfirmarClaveNueva = new Krypton.Toolkit.KryptonButton();
            ErrValidar = new ErrorProvider(components);
            LblEstado = new Label();
            TxtRepetirClaveNueva = new TextBox();
            ChkRepetirClave = new CheckBox();
            ((System.ComponentModel.ISupportInitialize)PnlSuperior).BeginInit();
            PnlSuperior.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ErrValidar).BeginInit();
            SuspendLayout();
            // 
            // PnlSuperior
            // 
            PnlSuperior.Controls.Add(BtnVolver);
            PnlSuperior.Dock = DockStyle.Top;
            PnlSuperior.Location = new Point(0, 0);
            PnlSuperior.Margin = new Padding(2);
            PnlSuperior.Name = "PnlSuperior";
            PnlSuperior.Size = new Size(480, 37);
            PnlSuperior.StateCommon.Color1 = Color.FromArgb(1, 0, 138);
            PnlSuperior.StateCommon.Color2 = Color.Blue;
            PnlSuperior.StateCommon.ColorAngle = -100F;
            PnlSuperior.StateCommon.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Dashed;
            PnlSuperior.TabIndex = 2;
            PnlSuperior.MouseDown += PnlSuperior_MouseDown;
            // 
            // BtnVolver
            // 
            BtnVolver.Cursor = Cursors.Hand;
            BtnVolver.Image = Properties.Resources.volver;
            BtnVolver.Location = new Point(445, 6);
            BtnVolver.Margin = new Padding(2);
            BtnVolver.Name = "BtnVolver";
            BtnVolver.Size = new Size(22, 23);
            BtnVolver.TabIndex = 8;
            BtnVolver.UseVisualStyleBackColor = true;
            BtnVolver.Click += BtnVolver_Click;
            // 
            // LblClaveActual
            // 
            LblClaveActual.BackColor = Color.Transparent;
            LblClaveActual.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblClaveActual.ForeColor = Color.Black;
            LblClaveActual.Location = new Point(0, 82);
            LblClaveActual.Margin = new Padding(2, 0, 2, 0);
            LblClaveActual.Name = "LblClaveActual";
            LblClaveActual.Size = new Size(480, 32);
            LblClaveActual.TabIndex = 0;
            LblClaveActual.Text = "Ingrese su contraseña actual:";
            LblClaveActual.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // TxtClaveActual
            // 
            TxtClaveActual.BackColor = Color.White;
            TxtClaveActual.BorderStyle = BorderStyle.FixedSingle;
            TxtClaveActual.Cursor = Cursors.Hand;
            TxtClaveActual.ForeColor = Color.Black;
            TxtClaveActual.Location = new Point(134, 138);
            TxtClaveActual.Margin = new Padding(2);
            TxtClaveActual.Name = "TxtClaveActual";
            TxtClaveActual.PlaceholderText = "Contraseña actual";
            TxtClaveActual.Size = new Size(212, 27);
            TxtClaveActual.TabIndex = 2;
            TxtClaveActual.UseSystemPasswordChar = true;
            // 
            // BtnConfirmarClaveActual
            // 
            BtnConfirmarClaveActual.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom1;
            BtnConfirmarClaveActual.Cursor = Cursors.Hand;
            BtnConfirmarClaveActual.Location = new Point(172, 256);
            BtnConfirmarClaveActual.Margin = new Padding(2);
            BtnConfirmarClaveActual.Name = "BtnConfirmarClaveActual";
            BtnConfirmarClaveActual.OverrideDefault.Back.Color1 = Color.FromArgb(85, 184, 248);
            BtnConfirmarClaveActual.OverrideDefault.Back.Color2 = Color.FromArgb(29, 62, 175);
            BtnConfirmarClaveActual.PaletteMode = Krypton.Toolkit.PaletteMode.ProfessionalSystem;
            BtnConfirmarClaveActual.Size = new Size(140, 27);
            BtnConfirmarClaveActual.StateCommon.Back.Color1 = Color.FromArgb(29, 62, 175);
            BtnConfirmarClaveActual.StateCommon.Back.Color2 = Color.FromArgb(85, 184, 248);
            BtnConfirmarClaveActual.StateCommon.Back.ColorAngle = -3F;
            BtnConfirmarClaveActual.StateCommon.Border.GraphicsHint = Krypton.Toolkit.PaletteGraphicsHint.AntiAlias;
            BtnConfirmarClaveActual.StateCommon.Border.Rounding = 11F;
            BtnConfirmarClaveActual.StateCommon.Content.ShortText.Color1 = Color.Black;
            BtnConfirmarClaveActual.StateCommon.Content.ShortText.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnConfirmarClaveActual.StatePressed.Back.Color1 = Color.Navy;
            BtnConfirmarClaveActual.StatePressed.Back.Color2 = Color.DodgerBlue;
            BtnConfirmarClaveActual.TabIndex = 4;
            BtnConfirmarClaveActual.Values.DropDownArrowColor = Color.Empty;
            BtnConfirmarClaveActual.Values.Text = "Confirmar";
            BtnConfirmarClaveActual.Click += BtnConfirmarClaveActual_Click;
            // 
            // ChkMostrarClave
            // 
            ChkMostrarClave.AutoSize = true;
            ChkMostrarClave.Cursor = Cursors.Hand;
            ChkMostrarClave.Font = new Font("Segoe UI", 7F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ChkMostrarClave.ForeColor = Color.Black;
            ChkMostrarClave.Location = new Point(226, 170);
            ChkMostrarClave.Margin = new Padding(2);
            ChkMostrarClave.Name = "ChkMostrarClave";
            ChkMostrarClave.Size = new Size(131, 19);
            ChkMostrarClave.TabIndex = 3;
            ChkMostrarClave.Text = "Mostrar contraseña";
            ChkMostrarClave.UseMnemonic = false;
            ChkMostrarClave.UseVisualStyleBackColor = true;
            ChkMostrarClave.CheckedChanged += ChkMostrarClave_CheckedChanged;
            // 
            // LblClaveNueva
            // 
            LblClaveNueva.BackColor = Color.Transparent;
            LblClaveNueva.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblClaveNueva.ForeColor = Color.Black;
            LblClaveNueva.Location = new Point(0, 54);
            LblClaveNueva.Margin = new Padding(2, 0, 2, 0);
            LblClaveNueva.Name = "LblClaveNueva";
            LblClaveNueva.Size = new Size(480, 32);
            LblClaveNueva.TabIndex = 80;
            LblClaveNueva.Text = "Ingrese su contraseña nueva:";
            LblClaveNueva.TextAlign = ContentAlignment.MiddleCenter;
            LblClaveNueva.Visible = false;
            // 
            // TxtClaveNueva
            // 
            TxtClaveNueva.BackColor = Color.White;
            TxtClaveNueva.BorderStyle = BorderStyle.FixedSingle;
            TxtClaveNueva.Cursor = Cursors.Hand;
            TxtClaveNueva.ForeColor = Color.Black;
            TxtClaveNueva.Location = new Point(134, 114);
            TxtClaveNueva.Margin = new Padding(2);
            TxtClaveNueva.Name = "TxtClaveNueva";
            TxtClaveNueva.PlaceholderText = "Contraseña nueva";
            TxtClaveNueva.Size = new Size(212, 27);
            TxtClaveNueva.TabIndex = 5;
            TxtClaveNueva.Text = "2";
            TxtClaveNueva.UseSystemPasswordChar = true;
            TxtClaveNueva.Visible = false;
            // 
            // ChkMostrarClaveNueva
            // 
            ChkMostrarClaveNueva.AutoSize = true;
            ChkMostrarClaveNueva.Cursor = Cursors.Hand;
            ChkMostrarClaveNueva.Font = new Font("Segoe UI", 7F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ChkMostrarClaveNueva.ForeColor = Color.Black;
            ChkMostrarClaveNueva.Location = new Point(226, 146);
            ChkMostrarClaveNueva.Margin = new Padding(2);
            ChkMostrarClaveNueva.Name = "ChkMostrarClaveNueva";
            ChkMostrarClaveNueva.Size = new Size(131, 19);
            ChkMostrarClaveNueva.TabIndex = 30;
            ChkMostrarClaveNueva.Text = "Mostrar contraseña";
            ChkMostrarClaveNueva.UseMnemonic = false;
            ChkMostrarClaveNueva.UseVisualStyleBackColor = true;
            ChkMostrarClaveNueva.Visible = false;
            ChkMostrarClaveNueva.CheckedChanged += ChkMostrarClaveNueva_CheckedChanged;
            // 
            // BtnConfirmarClaveNueva
            // 
            BtnConfirmarClaveNueva.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom1;
            BtnConfirmarClaveNueva.Cursor = Cursors.Hand;
            BtnConfirmarClaveNueva.Location = new Point(172, 264);
            BtnConfirmarClaveNueva.Margin = new Padding(2);
            BtnConfirmarClaveNueva.Name = "BtnConfirmarClaveNueva";
            BtnConfirmarClaveNueva.OverrideDefault.Back.Color1 = Color.FromArgb(85, 184, 248);
            BtnConfirmarClaveNueva.OverrideDefault.Back.Color2 = Color.FromArgb(29, 62, 175);
            BtnConfirmarClaveNueva.PaletteMode = Krypton.Toolkit.PaletteMode.ProfessionalSystem;
            BtnConfirmarClaveNueva.Size = new Size(140, 27);
            BtnConfirmarClaveNueva.StateCommon.Back.Color1 = Color.FromArgb(29, 62, 175);
            BtnConfirmarClaveNueva.StateCommon.Back.Color2 = Color.FromArgb(85, 184, 248);
            BtnConfirmarClaveNueva.StateCommon.Back.ColorAngle = -3F;
            BtnConfirmarClaveNueva.StateCommon.Border.GraphicsHint = Krypton.Toolkit.PaletteGraphicsHint.AntiAlias;
            BtnConfirmarClaveNueva.StateCommon.Border.Rounding = 11F;
            BtnConfirmarClaveNueva.StateCommon.Content.ShortText.Color1 = Color.Black;
            BtnConfirmarClaveNueva.StateCommon.Content.ShortText.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnConfirmarClaveNueva.StatePressed.Back.Color1 = Color.Navy;
            BtnConfirmarClaveNueva.StatePressed.Back.Color2 = Color.DodgerBlue;
            BtnConfirmarClaveNueva.TabIndex = 7;
            BtnConfirmarClaveNueva.Values.DropDownArrowColor = Color.Empty;
            BtnConfirmarClaveNueva.Values.Text = "Confirmar";
            BtnConfirmarClaveNueva.Visible = false;
            BtnConfirmarClaveNueva.Click += BtnConfirmarClaveNueva_Click;
            // 
            // ErrValidar
            // 
            ErrValidar.ContainerControl = this;
            // 
            // LblEstado
            // 
            LblEstado.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblEstado.Location = new Point(2, 229);
            LblEstado.Margin = new Padding(2, 0, 2, 0);
            LblEstado.Name = "LblEstado";
            LblEstado.Size = new Size(480, 26);
            LblEstado.TabIndex = 21;
            LblEstado.Text = "label1";
            LblEstado.TextAlign = ContentAlignment.MiddleCenter;
            LblEstado.Visible = false;
            // 
            // TxtRepetirClaveNueva
            // 
            TxtRepetirClaveNueva.BackColor = Color.White;
            TxtRepetirClaveNueva.BorderStyle = BorderStyle.FixedSingle;
            TxtRepetirClaveNueva.Cursor = Cursors.Hand;
            TxtRepetirClaveNueva.ForeColor = Color.Black;
            TxtRepetirClaveNueva.Location = new Point(134, 174);
            TxtRepetirClaveNueva.Margin = new Padding(2);
            TxtRepetirClaveNueva.Name = "TxtRepetirClaveNueva";
            TxtRepetirClaveNueva.PlaceholderText = "Repita su contraseña";
            TxtRepetirClaveNueva.Size = new Size(212, 27);
            TxtRepetirClaveNueva.TabIndex = 6;
            TxtRepetirClaveNueva.Text = "1";
            TxtRepetirClaveNueva.UseSystemPasswordChar = true;
            TxtRepetirClaveNueva.Visible = false;
            // 
            // ChkRepetirClave
            // 
            ChkRepetirClave.AutoSize = true;
            ChkRepetirClave.Cursor = Cursors.Hand;
            ChkRepetirClave.Font = new Font("Segoe UI", 7F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ChkRepetirClave.ForeColor = Color.Black;
            ChkRepetirClave.Location = new Point(226, 206);
            ChkRepetirClave.Margin = new Padding(2);
            ChkRepetirClave.Name = "ChkRepetirClave";
            ChkRepetirClave.Size = new Size(131, 19);
            ChkRepetirClave.TabIndex = 31;
            ChkRepetirClave.Text = "Mostrar contraseña";
            ChkRepetirClave.UseMnemonic = false;
            ChkRepetirClave.UseVisualStyleBackColor = true;
            ChkRepetirClave.Visible = false;
            ChkRepetirClave.CheckedChanged += ChkRepetirClave_CheckedChanged;
            // 
            // ModificarClave
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(ChkRepetirClave);
            Controls.Add(TxtRepetirClaveNueva);
            Controls.Add(LblEstado);
            Controls.Add(BtnConfirmarClaveNueva);
            Controls.Add(ChkMostrarClaveNueva);
            Controls.Add(TxtClaveNueva);
            Controls.Add(LblClaveNueva);
            Controls.Add(ChkMostrarClave);
            Controls.Add(BtnConfirmarClaveActual);
            Controls.Add(TxtClaveActual);
            Controls.Add(LblClaveActual);
            Controls.Add(PnlSuperior);
            Margin = new Padding(2);
            Name = "ModificarClave";
            Size = new Size(480, 320);
            ((System.ComponentModel.ISupportInitialize)PnlSuperior).EndInit();
            PnlSuperior.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)ErrValidar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Krypton.Toolkit.KryptonPanel PnlSuperior;
        private Button BtnVolver;
        private Label LblClaveActual;
        private TextBox TxtClaveActual;
        private Krypton.Toolkit.KryptonButton BtnConfirmarClaveActual;
        private CheckBox ChkMostrarClave;
        private Label LblClaveNueva;
        private TextBox TxtClaveNueva;
        private CheckBox ChkMostrarClaveNueva;
        private Krypton.Toolkit.KryptonButton BtnConfirmarClaveNueva;
        private ErrorProvider ErrValidar;
        private Label LblEstado;
        private TextBox TxtRepetirClaveNueva;
        private CheckBox ChkRepetirClave;
    }
}
