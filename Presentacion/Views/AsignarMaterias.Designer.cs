namespace Presentacion.Views
{
    partial class AsignarMaterias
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
            LblDocente = new Label();
            CmbDocente = new ComboBox();
            CmbAsignatura = new ComboBox();
            BtnAsignar = new Krypton.Toolkit.KryptonButton();
            LblEstado = new Label();
            ErrValidar = new ErrorProvider(components);
            CmbSemestre = new ComboBox();
            LblSemestre = new Label();
            LblSeccion = new Label();
            LblAsignatura = new Label();
            CmbSeccion = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)PnlSuperior).BeginInit();
            PnlSuperior.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ErrValidar).BeginInit();
            SuspendLayout();
            // 
            // PnlSuperior
            // 
            PnlSuperior.Controls.Add(BtnVolver);
            PnlSuperior.Controls.Add(LblTitulo);
            PnlSuperior.Dock = DockStyle.Top;
            PnlSuperior.Location = new Point(0, 0);
            PnlSuperior.Margin = new Padding(2);
            PnlSuperior.Name = "PnlSuperior";
            PnlSuperior.Size = new Size(515, 42);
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
            BtnVolver.Location = new Point(469, 9);
            BtnVolver.Margin = new Padding(2);
            BtnVolver.Name = "BtnVolver";
            BtnVolver.Size = new Size(22, 23);
            BtnVolver.TabIndex = 10;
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
            LblTitulo.Location = new Point(17, 5);
            LblTitulo.Margin = new Padding(2, 0, 2, 0);
            LblTitulo.Name = "LblTitulo";
            LblTitulo.Size = new Size(234, 28);
            LblTitulo.TabIndex = 1;
            LblTitulo.Text = "Asignación de Materias";
            // 
            // LblDocente
            // 
            LblDocente.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblDocente.ForeColor = Color.Black;
            LblDocente.Location = new Point(2, 196);
            LblDocente.Margin = new Padding(2, 0, 2, 0);
            LblDocente.Name = "LblDocente";
            LblDocente.Size = new Size(513, 35);
            LblDocente.TabIndex = 8;
            LblDocente.Text = "Ingrese docente:";
            LblDocente.TextAlign = ContentAlignment.TopCenter;
            // 
            // CmbDocente
            // 
            CmbDocente.Anchor = AnchorStyles.Top;
            CmbDocente.Cursor = Cursors.Hand;
            CmbDocente.DropDownStyle = ComboBoxStyle.DropDownList;
            CmbDocente.FormattingEnabled = true;
            CmbDocente.Location = new Point(118, 227);
            CmbDocente.Margin = new Padding(2);
            CmbDocente.Name = "CmbDocente";
            CmbDocente.Size = new Size(284, 28);
            CmbDocente.TabIndex = 3;
            // 
            // CmbAsignatura
            // 
            CmbAsignatura.Anchor = AnchorStyles.Top;
            CmbAsignatura.Cursor = Cursors.Hand;
            CmbAsignatura.DropDownStyle = ComboBoxStyle.DropDownList;
            CmbAsignatura.FormattingEnabled = true;
            CmbAsignatura.Location = new Point(117, 157);
            CmbAsignatura.Margin = new Padding(2);
            CmbAsignatura.Name = "CmbAsignatura";
            CmbAsignatura.Size = new Size(284, 28);
            CmbAsignatura.TabIndex = 2;
            // 
            // BtnAsignar
            // 
            BtnAsignar.Anchor = AnchorStyles.Top;
            BtnAsignar.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom1;
            BtnAsignar.Cursor = Cursors.Hand;
            BtnAsignar.Location = new Point(186, 372);
            BtnAsignar.Margin = new Padding(2);
            BtnAsignar.Name = "BtnAsignar";
            BtnAsignar.OverrideDefault.Back.Color1 = Color.FromArgb(85, 184, 248);
            BtnAsignar.OverrideDefault.Back.Color2 = Color.FromArgb(29, 62, 175);
            BtnAsignar.PaletteMode = Krypton.Toolkit.PaletteMode.ProfessionalSystem;
            BtnAsignar.Size = new Size(148, 30);
            BtnAsignar.StateCommon.Back.Color1 = Color.FromArgb(29, 62, 175);
            BtnAsignar.StateCommon.Back.Color2 = Color.FromArgb(85, 184, 248);
            BtnAsignar.StateCommon.Back.ColorAngle = -3F;
            BtnAsignar.StateCommon.Border.GraphicsHint = Krypton.Toolkit.PaletteGraphicsHint.AntiAlias;
            BtnAsignar.StateCommon.Border.Rounding = 11F;
            BtnAsignar.StateCommon.Content.ShortText.Color1 = Color.Black;
            BtnAsignar.StateCommon.Content.ShortText.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnAsignar.StatePressed.Back.Color1 = Color.Navy;
            BtnAsignar.StatePressed.Back.Color2 = Color.DodgerBlue;
            BtnAsignar.TabIndex = 5;
            BtnAsignar.Values.DropDownArrowColor = Color.Empty;
            BtnAsignar.Values.Text = "Asignar";
            BtnAsignar.Click += BtnAsignar_Click;
            // 
            // LblEstado
            // 
            LblEstado.Anchor = AnchorStyles.None;
            LblEstado.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblEstado.ForeColor = Color.Black;
            LblEstado.Location = new Point(0, 338);
            LblEstado.Margin = new Padding(2, 0, 2, 0);
            LblEstado.Name = "LblEstado";
            LblEstado.Size = new Size(515, 18);
            LblEstado.TabIndex = 12;
            LblEstado.Text = "label1";
            LblEstado.TextAlign = ContentAlignment.MiddleCenter;
            LblEstado.Visible = false;
            // 
            // ErrValidar
            // 
            ErrValidar.ContainerControl = this;
            // 
            // CmbSemestre
            // 
            CmbSemestre.Anchor = AnchorStyles.None;
            CmbSemestre.BackColor = Color.White;
            CmbSemestre.Cursor = Cursors.Hand;
            CmbSemestre.DropDownStyle = ComboBoxStyle.DropDownList;
            CmbSemestre.ForeColor = Color.Black;
            CmbSemestre.FormattingEnabled = true;
            CmbSemestre.Items.AddRange(new object[] { "1", "2", "3", "4", "5", "6", "7", "8" });
            CmbSemestre.Location = new Point(166, 87);
            CmbSemestre.Margin = new Padding(2);
            CmbSemestre.Name = "CmbSemestre";
            CmbSemestre.Size = new Size(177, 28);
            CmbSemestre.TabIndex = 1;
            CmbSemestre.SelectionChangeCommitted += CmbSemestre_SelectionChangeCommitted;
            // 
            // LblSemestre
            // 
            LblSemestre.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblSemestre.ForeColor = Color.Black;
            LblSemestre.Location = new Point(2, 56);
            LblSemestre.Margin = new Padding(2, 0, 2, 0);
            LblSemestre.Name = "LblSemestre";
            LblSemestre.Size = new Size(515, 34);
            LblSemestre.TabIndex = 14;
            LblSemestre.Text = "Ingrese semestre:";
            LblSemestre.TextAlign = ContentAlignment.TopCenter;
            // 
            // LblSeccion
            // 
            LblSeccion.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblSeccion.ForeColor = Color.Black;
            LblSeccion.Location = new Point(1, 266);
            LblSeccion.Margin = new Padding(2, 0, 2, 0);
            LblSeccion.Name = "LblSeccion";
            LblSeccion.Size = new Size(513, 35);
            LblSeccion.TabIndex = 16;
            LblSeccion.Text = "Ingrese sección:";
            LblSeccion.TextAlign = ContentAlignment.TopCenter;
            // 
            // LblAsignatura
            // 
            LblAsignatura.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblAsignatura.ForeColor = Color.Black;
            LblAsignatura.Location = new Point(0, 126);
            LblAsignatura.Margin = new Padding(2, 0, 2, 0);
            LblAsignatura.Name = "LblAsignatura";
            LblAsignatura.Size = new Size(515, 34);
            LblAsignatura.TabIndex = 17;
            LblAsignatura.Text = "Ingrese asignatura:";
            LblAsignatura.TextAlign = ContentAlignment.TopCenter;
            // 
            // CmbSeccion
            // 
            CmbSeccion.Anchor = AnchorStyles.Top;
            CmbSeccion.Cursor = Cursors.Hand;
            CmbSeccion.DropDownStyle = ComboBoxStyle.DropDownList;
            CmbSeccion.FormattingEnabled = true;
            CmbSeccion.Items.AddRange(new object[] { "D1", "D2", "D3", "D4" });
            CmbSeccion.Location = new Point(115, 297);
            CmbSeccion.Margin = new Padding(2);
            CmbSeccion.Name = "CmbSeccion";
            CmbSeccion.Size = new Size(284, 28);
            CmbSeccion.TabIndex = 4;
            // 
            // AsignarMaterias
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(CmbSeccion);
            Controls.Add(CmbAsignatura);
            Controls.Add(LblAsignatura);
            Controls.Add(LblSeccion);
            Controls.Add(CmbSemestre);
            Controls.Add(LblSemestre);
            Controls.Add(LblEstado);
            Controls.Add(CmbDocente);
            Controls.Add(BtnAsignar);
            Controls.Add(LblDocente);
            Controls.Add(PnlSuperior);
            Margin = new Padding(2);
            Name = "AsignarMaterias";
            Size = new Size(515, 423);
            Load += AsignarMaterias_Load;
            ((System.ComponentModel.ISupportInitialize)PnlSuperior).EndInit();
            PnlSuperior.ResumeLayout(false);
            PnlSuperior.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ErrValidar).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Krypton.Toolkit.KryptonPanel PnlSuperior;
        private Label LblTitulo;
        private Label LblDocente;
        private Krypton.Toolkit.KryptonButton BtnAsignar;
        private Label LblEstado;
        private ComboBox CmbAsignatura;
        private ComboBox CmbDocente;
        private ErrorProvider ErrValidar;
        private Button BtnVolver;
        private ComboBox CmbSemestre;
        private Label LblSemestre;
        private Label LblAsignatura;
        private Label LblSeccion;
        private ComboBox CmbSeccion;
    }
}
