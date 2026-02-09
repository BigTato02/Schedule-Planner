namespace Presentacion.Views
{
    partial class AgregarAsignaturas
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
            LblTitulo = new Label();
            CmbSeccion = new ComboBox();
            TxtAsignatura = new TextBox();
            LblSemestre = new Label();
            LblSeccion = new Label();
            LblAsignatura = new Label();
            CmbSemestre = new ComboBox();
            LblEstado = new Label();
            BtnAgregarAsignatura = new Krypton.Toolkit.KryptonButton();
            ErrValidar = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)PnlSuperior).BeginInit();
            PnlSuperior.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ErrValidar).BeginInit();
            SuspendLayout();
            // 
            // PnlSuperior
            // 
            PnlSuperior.Controls.Add(BtnVolver);
            PnlSuperior.Controls.Add(LblTitulo);
            PnlSuperior.Location = new Point(0, 0);
            PnlSuperior.Margin = new Padding(2);
            PnlSuperior.Name = "PnlSuperior";
            PnlSuperior.Size = new Size(517, 55);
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
            BtnVolver.Location = new Point(476, 14);
            BtnVolver.Margin = new Padding(2);
            BtnVolver.Name = "BtnVolver";
            BtnVolver.Size = new Size(22, 23);
            BtnVolver.TabIndex = 0;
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
            LblTitulo.Location = new Point(15, 11);
            LblTitulo.Margin = new Padding(2, 0, 2, 0);
            LblTitulo.Name = "LblTitulo";
            LblTitulo.Size = new Size(206, 28);
            LblTitulo.TabIndex = 1;
            LblTitulo.Text = "Agregar Asignaturas";
            // 
            // CmbSeccion
            // 
            CmbSeccion.Anchor = AnchorStyles.None;
            CmbSeccion.BackColor = Color.White;
            CmbSeccion.Cursor = Cursors.Hand;
            CmbSeccion.DropDownStyle = ComboBoxStyle.DropDownList;
            CmbSeccion.ForeColor = Color.Black;
            CmbSeccion.FormattingEnabled = true;
            CmbSeccion.Items.AddRange(new object[] { "D1", "D2" });
            CmbSeccion.Location = new Point(171, 193);
            CmbSeccion.Margin = new Padding(2);
            CmbSeccion.Name = "CmbSeccion";
            CmbSeccion.Size = new Size(176, 28);
            CmbSeccion.TabIndex = 2;
            // 
            // TxtAsignatura
            // 
            TxtAsignatura.Anchor = AnchorStyles.None;
            TxtAsignatura.BackColor = Color.White;
            TxtAsignatura.BorderStyle = BorderStyle.FixedSingle;
            TxtAsignatura.Cursor = Cursors.Hand;
            TxtAsignatura.ForeColor = Color.Black;
            TxtAsignatura.Location = new Point(171, 279);
            TxtAsignatura.Margin = new Padding(2);
            TxtAsignatura.Name = "TxtAsignatura";
            TxtAsignatura.PlaceholderText = "Asignatura";
            TxtAsignatura.Size = new Size(182, 27);
            TxtAsignatura.TabIndex = 3;
            // 
            // LblSemestre
            // 
            LblSemestre.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblSemestre.ForeColor = Color.Black;
            LblSemestre.Location = new Point(0, 65);
            LblSemestre.Margin = new Padding(2, 0, 2, 0);
            LblSemestre.Name = "LblSemestre";
            LblSemestre.Size = new Size(515, 34);
            LblSemestre.TabIndex = 8;
            LblSemestre.Text = "Ingrese semestre:";
            LblSemestre.TextAlign = ContentAlignment.BottomCenter;
            // 
            // LblSeccion
            // 
            LblSeccion.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblSeccion.ForeColor = Color.Black;
            LblSeccion.Location = new Point(-1, 235);
            LblSeccion.Margin = new Padding(2, 0, 2, 0);
            LblSeccion.Name = "LblSeccion";
            LblSeccion.Size = new Size(515, 34);
            LblSeccion.TabIndex = 10;
            LblSeccion.Text = "Ingrese sección:";
            LblSeccion.TextAlign = ContentAlignment.BottomCenter;
            // 
            // LblAsignatura
            // 
            LblAsignatura.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblAsignatura.ForeColor = Color.Black;
            LblAsignatura.Location = new Point(-1, 149);
            LblAsignatura.Margin = new Padding(2, 0, 2, 0);
            LblAsignatura.Name = "LblAsignatura";
            LblAsignatura.Size = new Size(515, 34);
            LblAsignatura.TabIndex = 9;
            LblAsignatura.Text = "Ingrese asignatura:";
            LblAsignatura.TextAlign = ContentAlignment.BottomCenter;
            // 
            // CmbSemestre
            // 
            CmbSemestre.Anchor = AnchorStyles.None;
            CmbSemestre.BackColor = Color.White;
            CmbSemestre.Cursor = Cursors.Hand;
            CmbSemestre.DropDownStyle = ComboBoxStyle.DropDownList;
            CmbSemestre.ForeColor = Color.Black;
            CmbSemestre.FormattingEnabled = true;
            CmbSemestre.Items.AddRange(new object[] { "Primer semestre", "Segundo semestre", "Tercer semestre", "Cuarto semestre", "Quinto semestre", "Sexto semestre", "Séptimo semestre", "Octavo semestre" });
            CmbSemestre.Location = new Point(171, 109);
            CmbSemestre.Margin = new Padding(2);
            CmbSemestre.Name = "CmbSemestre";
            CmbSemestre.Size = new Size(177, 28);
            CmbSemestre.TabIndex = 1;
            // 
            // LblEstado
            // 
            LblEstado.Anchor = AnchorStyles.None;
            LblEstado.AutoSize = true;
            LblEstado.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblEstado.ForeColor = Color.Black;
            LblEstado.Location = new Point(237, 327);
            LblEstado.Margin = new Padding(2, 0, 2, 0);
            LblEstado.Name = "LblEstado";
            LblEstado.Size = new Size(52, 18);
            LblEstado.TabIndex = 12;
            LblEstado.Text = "label1";
            LblEstado.TextAlign = ContentAlignment.MiddleCenter;
            LblEstado.Visible = false;
            // 
            // BtnAgregarAsignatura
            // 
            BtnAgregarAsignatura.Anchor = AnchorStyles.Top;
            BtnAgregarAsignatura.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom1;
            BtnAgregarAsignatura.Cursor = Cursors.Hand;
            BtnAgregarAsignatura.Location = new Point(171, 363);
            BtnAgregarAsignatura.Margin = new Padding(2);
            BtnAgregarAsignatura.Name = "BtnAgregarAsignatura";
            BtnAgregarAsignatura.OverrideDefault.Back.Color1 = Color.FromArgb(85, 184, 248);
            BtnAgregarAsignatura.OverrideDefault.Back.Color2 = Color.FromArgb(29, 62, 175);
            BtnAgregarAsignatura.PaletteMode = Krypton.Toolkit.PaletteMode.ProfessionalSystem;
            BtnAgregarAsignatura.Size = new Size(177, 27);
            BtnAgregarAsignatura.StateCommon.Back.Color1 = Color.FromArgb(29, 62, 175);
            BtnAgregarAsignatura.StateCommon.Back.Color2 = Color.FromArgb(85, 184, 248);
            BtnAgregarAsignatura.StateCommon.Back.ColorAngle = -3F;
            BtnAgregarAsignatura.StateCommon.Border.GraphicsHint = Krypton.Toolkit.PaletteGraphicsHint.AntiAlias;
            BtnAgregarAsignatura.StateCommon.Border.Rounding = 11F;
            BtnAgregarAsignatura.StateCommon.Content.ShortText.Color1 = Color.Black;
            BtnAgregarAsignatura.StateCommon.Content.ShortText.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnAgregarAsignatura.StatePressed.Back.Color1 = Color.Navy;
            BtnAgregarAsignatura.StatePressed.Back.Color2 = Color.DodgerBlue;
            BtnAgregarAsignatura.TabIndex = 4;
            BtnAgregarAsignatura.Values.DropDownArrowColor = Color.Empty;
            BtnAgregarAsignatura.Values.Text = "Agregar";
            BtnAgregarAsignatura.Click += BtnAgregarAsignatura_Click;
            // 
            // ErrValidar
            // 
            ErrValidar.ContainerControl = this;
            // 
            // AgregarAsignaturas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(CmbSeccion);
            Controls.Add(BtnAgregarAsignatura);
            Controls.Add(LblEstado);
            Controls.Add(LblSeccion);
            Controls.Add(TxtAsignatura);
            Controls.Add(CmbSemestre);
            Controls.Add(PnlSuperior);
            Controls.Add(LblAsignatura);
            Controls.Add(LblSemestre);
            DoubleBuffered = true;
            Margin = new Padding(2);
            Name = "AgregarAsignaturas";
            Size = new Size(515, 423);
            ((System.ComponentModel.ISupportInitialize)PnlSuperior).EndInit();
            PnlSuperior.ResumeLayout(false);
            PnlSuperior.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ErrValidar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Krypton.Toolkit.KryptonPanel PnlSuperior;
        private Label LblTitulo;
        private TextBox TxtAsignatura;
        private Label LblSemestre;
        private Label LblSeccion;
        private Label LblAsignatura;
        private Krypton.Toolkit.KryptonButton BtnAgregarAsignatura;
        private Label LblEstado;
        private ComboBox CmbSemestre;
        private ComboBox CmbSeccion;
        private ErrorProvider ErrValidar;
        private Button BtnVolver;
    }
}
