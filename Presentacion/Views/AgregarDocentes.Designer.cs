namespace Presentacion.Views
{
    partial class AgregarDocentes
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
            LblNombre = new Label();
            LblApellido = new Label();
            LblCedula = new Label();
            BtnAgregarDocente = new Krypton.Toolkit.KryptonButton();
            ErrValidar = new ErrorProvider(components);
            TxtCedula = new TextBox();
            TxtApellido = new TextBox();
            TxtNombre = new TextBox();
            LblEstado = new Label();
            PnlSuperior = new Krypton.Toolkit.KryptonPanel();
            BtnVolver = new Button();
            LblTitulo = new Label();
            ((System.ComponentModel.ISupportInitialize)ErrValidar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PnlSuperior).BeginInit();
            PnlSuperior.SuspendLayout();
            SuspendLayout();
            // 
            // LblNombre
            // 
            LblNombre.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblNombre.ForeColor = Color.Black;
            LblNombre.Location = new Point(3, 147);
            LblNombre.Margin = new Padding(2, 0, 2, 0);
            LblNombre.Name = "LblNombre";
            LblNombre.Size = new Size(491, 40);
            LblNombre.TabIndex = 8;
            LblNombre.Text = "Ingrese nombres:";
            LblNombre.TextAlign = ContentAlignment.BottomCenter;
            // 
            // LblApellido
            // 
            LblApellido.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblApellido.ForeColor = Color.Black;
            LblApellido.Location = new Point(0, 232);
            LblApellido.Margin = new Padding(2, 0, 2, 0);
            LblApellido.Name = "LblApellido";
            LblApellido.Size = new Size(491, 40);
            LblApellido.TabIndex = 9;
            LblApellido.Text = "Ingrese apellidos:";
            LblApellido.TextAlign = ContentAlignment.BottomCenter;
            // 
            // LblCedula
            // 
            LblCedula.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblCedula.ForeColor = Color.Black;
            LblCedula.Location = new Point(1, 61);
            LblCedula.Margin = new Padding(2, 0, 2, 0);
            LblCedula.Name = "LblCedula";
            LblCedula.Size = new Size(495, 40);
            LblCedula.TabIndex = 10;
            LblCedula.Text = "Ingrese cédula de identidad:";
            LblCedula.TextAlign = ContentAlignment.BottomCenter;
            // 
            // BtnAgregarDocente
            // 
            BtnAgregarDocente.Anchor = AnchorStyles.Top;
            BtnAgregarDocente.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom1;
            BtnAgregarDocente.Cursor = Cursors.Hand;
            BtnAgregarDocente.Location = new Point(161, 363);
            BtnAgregarDocente.Margin = new Padding(2, 3, 2, 3);
            BtnAgregarDocente.Name = "BtnAgregarDocente";
            BtnAgregarDocente.OverrideDefault.Back.Color1 = Color.FromArgb(85, 184, 248);
            BtnAgregarDocente.OverrideDefault.Back.Color2 = Color.FromArgb(29, 62, 175);
            BtnAgregarDocente.PaletteMode = Krypton.Toolkit.PaletteMode.ProfessionalSystem;
            BtnAgregarDocente.Size = new Size(177, 27);
            BtnAgregarDocente.StateCommon.Back.Color1 = Color.FromArgb(29, 62, 175);
            BtnAgregarDocente.StateCommon.Back.Color2 = Color.FromArgb(85, 184, 248);
            BtnAgregarDocente.StateCommon.Back.ColorAngle = -3F;
            BtnAgregarDocente.StateCommon.Border.GraphicsHint = Krypton.Toolkit.PaletteGraphicsHint.AntiAlias;
            BtnAgregarDocente.StateCommon.Border.Rounding = 11F;
            BtnAgregarDocente.StateCommon.Content.ShortText.Color1 = Color.Black;
            BtnAgregarDocente.StateCommon.Content.ShortText.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnAgregarDocente.StatePressed.Back.Color1 = Color.Navy;
            BtnAgregarDocente.StatePressed.Back.Color2 = Color.DodgerBlue;
            BtnAgregarDocente.TabIndex = 5;
            BtnAgregarDocente.Values.DropDownArrowColor = Color.Empty;
            BtnAgregarDocente.Values.Text = "Agregar";
            BtnAgregarDocente.Click += BtnAgregarDocente_Click;
            // 
            // ErrValidar
            // 
            ErrValidar.ContainerControl = this;
            // 
            // TxtCedula
            // 
            TxtCedula.Anchor = AnchorStyles.None;
            TxtCedula.BackColor = Color.White;
            TxtCedula.BorderStyle = BorderStyle.FixedSingle;
            TxtCedula.Cursor = Cursors.Hand;
            TxtCedula.ForeColor = Color.Black;
            TxtCedula.Location = new Point(161, 115);
            TxtCedula.Margin = new Padding(2, 3, 2, 3);
            TxtCedula.MaxLength = 8;
            TxtCedula.Name = "TxtCedula";
            TxtCedula.PlaceholderText = "Cédula de Identidad";
            TxtCedula.Size = new Size(176, 27);
            TxtCedula.TabIndex = 2;
            TxtCedula.KeyPress += TxtCedula_KeyPress;
            // 
            // TxtApellido
            // 
            TxtApellido.Anchor = AnchorStyles.None;
            TxtApellido.BackColor = Color.White;
            TxtApellido.BorderStyle = BorderStyle.FixedSingle;
            TxtApellido.Cursor = Cursors.Hand;
            TxtApellido.ForeColor = Color.Black;
            TxtApellido.Location = new Point(162, 287);
            TxtApellido.Margin = new Padding(2, 3, 2, 3);
            TxtApellido.Name = "TxtApellido";
            TxtApellido.PlaceholderText = "Apellido";
            TxtApellido.Size = new Size(176, 27);
            TxtApellido.TabIndex = 4;
            // 
            // TxtNombre
            // 
            TxtNombre.Anchor = AnchorStyles.None;
            TxtNombre.BackColor = Color.White;
            TxtNombre.BorderStyle = BorderStyle.FixedSingle;
            TxtNombre.Cursor = Cursors.Hand;
            TxtNombre.ForeColor = Color.Black;
            TxtNombre.Location = new Point(162, 201);
            TxtNombre.Margin = new Padding(2, 3, 2, 3);
            TxtNombre.Name = "TxtNombre";
            TxtNombre.PlaceholderText = "Nombre";
            TxtNombre.Size = new Size(175, 27);
            TxtNombre.TabIndex = 3;
            // 
            // LblEstado
            // 
            LblEstado.Anchor = AnchorStyles.None;
            LblEstado.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblEstado.ForeColor = Color.Black;
            LblEstado.Location = new Point(0, 323);
            LblEstado.Margin = new Padding(2, 0, 2, 0);
            LblEstado.Name = "LblEstado";
            LblEstado.Size = new Size(496, 31);
            LblEstado.TabIndex = 12;
            LblEstado.Text = "label1";
            LblEstado.TextAlign = ContentAlignment.MiddleCenter;
            LblEstado.Visible = false;
            // 
            // PnlSuperior
            // 
            PnlSuperior.Controls.Add(BtnVolver);
            PnlSuperior.Controls.Add(LblTitulo);
            PnlSuperior.Dock = DockStyle.Top;
            PnlSuperior.Location = new Point(0, 0);
            PnlSuperior.Margin = new Padding(2, 3, 2, 3);
            PnlSuperior.Name = "PnlSuperior";
            PnlSuperior.Size = new Size(494, 48);
            PnlSuperior.StateCommon.Color1 = Color.FromArgb(1, 0, 138);
            PnlSuperior.StateCommon.Color2 = Color.Blue;
            PnlSuperior.StateCommon.ColorAngle = -160F;
            PnlSuperior.StateCommon.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Dashed;
            PnlSuperior.TabIndex = 1;
            PnlSuperior.MouseDown += PnlSuperior_MouseDown;
            // 
            // BtnVolver
            // 
            BtnVolver.Cursor = Cursors.Hand;
            BtnVolver.Image = Properties.Resources.volver;
            BtnVolver.Location = new Point(456, 12);
            BtnVolver.Margin = new Padding(2, 3, 2, 3);
            BtnVolver.Name = "BtnVolver";
            BtnVolver.Size = new Size(22, 23);
            BtnVolver.TabIndex = 9;
            BtnVolver.UseVisualStyleBackColor = true;
            BtnVolver.Click += BtnVolver_Click;
            // 
            // LblTitulo
            // 
            LblTitulo.Anchor = AnchorStyles.Left;
            LblTitulo.AutoSize = true;
            LblTitulo.BackColor = Color.Transparent;
            LblTitulo.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblTitulo.ForeColor = Color.White;
            LblTitulo.Location = new Point(29, 8);
            LblTitulo.Margin = new Padding(2, 0, 2, 0);
            LblTitulo.Name = "LblTitulo";
            LblTitulo.Size = new Size(182, 28);
            LblTitulo.TabIndex = 1;
            LblTitulo.Text = "Agregar Docentes";
            // 
            // AgregarDocentes
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(TxtApellido);
            Controls.Add(BtnAgregarDocente);
            Controls.Add(LblApellido);
            Controls.Add(LblEstado);
            Controls.Add(TxtCedula);
            Controls.Add(LblNombre);
            Controls.Add(TxtNombre);
            Controls.Add(PnlSuperior);
            Controls.Add(LblCedula);
            DoubleBuffered = true;
            Margin = new Padding(2, 3, 2, 3);
            Name = "AgregarDocentes";
            Size = new Size(494, 423);
            ((System.ComponentModel.ISupportInitialize)ErrValidar).EndInit();
            ((System.ComponentModel.ISupportInitialize)PnlSuperior).EndInit();
            PnlSuperior.ResumeLayout(false);
            PnlSuperior.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label LblNombre;
        private Label LblApellido;
        private Label LblCedula;
        private Krypton.Toolkit.KryptonButton BtnAgregarDocente;
        private ErrorProvider ErrValidar;
        private Krypton.Toolkit.KryptonPanel PnlSuperior;
        private Label LblTitulo;
        private TextBox TxtNombre;
        private TextBox TxtCedula;
        private TextBox TxtApellido;
        private Label LblEstado;
        private Button BtnVolver;
    }
}
