namespace Presentacion.Views
{
    partial class EditarAsignaturas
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
            TlpPrincipal = new TableLayoutPanel();
            PnlSuperior = new Krypton.Toolkit.KryptonPanel();
            BtnParaVolver = new Button();
            LblTitulo = new Label();
            PnlContenedor = new Krypton.Toolkit.KryptonPanel();
            TlpContenedorDeCampos = new TableLayoutPanel();
            TxtSeccion = new TextBox();
            TxtAsignatura = new TextBox();
            LblDocente = new Label();
            LblSemestre = new Label();
            LblAsignatura = new Label();
            LblSeccion = new Label();
            CmbDocente = new ComboBox();
            TxtSemestre = new TextBox();
            BtnConfirmar = new Krypton.Toolkit.KryptonButton();
            LblEstado = new Label();
            ErrValidar = new ErrorProvider(components);
            TlpPrincipal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)PnlSuperior).BeginInit();
            PnlSuperior.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)PnlContenedor).BeginInit();
            PnlContenedor.SuspendLayout();
            TlpContenedorDeCampos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ErrValidar).BeginInit();
            SuspendLayout();
            // 
            // TlpPrincipal
            // 
            TlpPrincipal.AutoSize = true;
            TlpPrincipal.BackColor = Color.White;
            TlpPrincipal.ColumnCount = 1;
            TlpPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            TlpPrincipal.Controls.Add(PnlSuperior, 0, 0);
            TlpPrincipal.Controls.Add(PnlContenedor, 0, 1);
            TlpPrincipal.Controls.Add(BtnConfirmar, 0, 3);
            TlpPrincipal.Controls.Add(LblEstado, 0, 2);
            TlpPrincipal.Dock = DockStyle.Fill;
            TlpPrincipal.Location = new Point(0, 0);
            TlpPrincipal.Margin = new Padding(2);
            TlpPrincipal.Name = "TlpPrincipal";
            TlpPrincipal.RowCount = 4;
            TlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            TlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 75F));
            TlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            TlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            TlpPrincipal.Size = new Size(420, 333);
            TlpPrincipal.TabIndex = 14;
            // 
            // PnlSuperior
            // 
            PnlSuperior.Controls.Add(BtnParaVolver);
            PnlSuperior.Controls.Add(LblTitulo);
            PnlSuperior.Dock = DockStyle.Top;
            PnlSuperior.Location = new Point(0, 0);
            PnlSuperior.Margin = new Padding(0);
            PnlSuperior.Name = "PnlSuperior";
            PnlSuperior.Size = new Size(420, 30);
            PnlSuperior.StateCommon.Color1 = Color.FromArgb(1, 0, 138);
            PnlSuperior.StateCommon.Color2 = Color.Blue;
            PnlSuperior.StateCommon.ColorAngle = -160F;
            PnlSuperior.StateCommon.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Dashed;
            PnlSuperior.TabIndex = 1;
            PnlSuperior.MouseDown += PnlSuperior_MouseDown;
            // 
            // BtnParaVolver
            // 
            BtnParaVolver.Anchor = AnchorStyles.Right;
            BtnParaVolver.Cursor = Cursors.Hand;
            BtnParaVolver.Image = Properties.Resources.volver;
            BtnParaVolver.Location = new Point(385, 5);
            BtnParaVolver.Margin = new Padding(2);
            BtnParaVolver.Name = "BtnParaVolver";
            BtnParaVolver.Size = new Size(20, 20);
            BtnParaVolver.TabIndex = 10;
            BtnParaVolver.UseVisualStyleBackColor = true;
            BtnParaVolver.Click += BtnParaVolver_Click;
            // 
            // LblTitulo
            // 
            LblTitulo.Anchor = AnchorStyles.Left;
            LblTitulo.AutoSize = true;
            LblTitulo.BackColor = Color.Transparent;
            LblTitulo.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblTitulo.ForeColor = Color.White;
            LblTitulo.Location = new Point(14, 6);
            LblTitulo.Margin = new Padding(2, 0, 2, 0);
            LblTitulo.Name = "LblTitulo";
            LblTitulo.Size = new Size(138, 20);
            LblTitulo.TabIndex = 1;
            LblTitulo.Text = "Editar Asignaturas";
            // 
            // PnlContenedor
            // 
            PnlContenedor.AutoSize = true;
            PnlContenedor.Controls.Add(TlpContenedorDeCampos);
            PnlContenedor.Dock = DockStyle.Fill;
            PnlContenedor.Location = new Point(2, 32);
            PnlContenedor.Margin = new Padding(2);
            PnlContenedor.Name = "PnlContenedor";
            PnlContenedor.Size = new Size(416, 223);
            PnlContenedor.StateCommon.Color1 = Color.White;
            PnlContenedor.StateCommon.Color2 = Color.White;
            PnlContenedor.TabIndex = 2;
            // 
            // TlpContenedorDeCampos
            // 
            TlpContenedorDeCampos.AutoSize = true;
            TlpContenedorDeCampos.ColumnCount = 1;
            TlpContenedorDeCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            TlpContenedorDeCampos.Controls.Add(TxtSeccion, 0, 7);
            TlpContenedorDeCampos.Controls.Add(TxtAsignatura, 0, 3);
            TlpContenedorDeCampos.Controls.Add(LblDocente, 0, 4);
            TlpContenedorDeCampos.Controls.Add(LblSemestre, 0, 0);
            TlpContenedorDeCampos.Controls.Add(LblAsignatura, 0, 2);
            TlpContenedorDeCampos.Controls.Add(LblSeccion, 0, 6);
            TlpContenedorDeCampos.Controls.Add(CmbDocente, 0, 5);
            TlpContenedorDeCampos.Controls.Add(TxtSemestre, 0, 1);
            TlpContenedorDeCampos.Dock = DockStyle.Fill;
            TlpContenedorDeCampos.Location = new Point(0, 0);
            TlpContenedorDeCampos.Margin = new Padding(2);
            TlpContenedorDeCampos.Name = "TlpContenedorDeCampos";
            TlpContenedorDeCampos.RowCount = 8;
            TlpContenedorDeCampos.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            TlpContenedorDeCampos.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            TlpContenedorDeCampos.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            TlpContenedorDeCampos.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            TlpContenedorDeCampos.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            TlpContenedorDeCampos.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            TlpContenedorDeCampos.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            TlpContenedorDeCampos.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            TlpContenedorDeCampos.Size = new Size(416, 223);
            TlpContenedorDeCampos.TabIndex = 0;
            // 
            // TxtSeccion
            // 
            TxtSeccion.Anchor = AnchorStyles.None;
            TxtSeccion.Enabled = false;
            TxtSeccion.Location = new Point(131, 194);
            TxtSeccion.Margin = new Padding(3, 2, 3, 2);
            TxtSeccion.Name = "TxtSeccion";
            TxtSeccion.Size = new Size(154, 23);
            TxtSeccion.TabIndex = 21;
            // 
            // TxtAsignatura
            // 
            TxtAsignatura.Anchor = AnchorStyles.None;
            TxtAsignatura.Enabled = false;
            TxtAsignatura.Location = new Point(131, 83);
            TxtAsignatura.Margin = new Padding(3, 2, 3, 2);
            TxtAsignatura.Name = "TxtAsignatura";
            TxtAsignatura.Size = new Size(154, 23);
            TxtAsignatura.TabIndex = 20;
            // 
            // LblDocente
            // 
            LblDocente.Anchor = AnchorStyles.Bottom;
            LblDocente.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblDocente.ForeColor = Color.Black;
            LblDocente.Location = new Point(2, 115);
            LblDocente.Margin = new Padding(2, 0, 2, 0);
            LblDocente.Name = "LblDocente";
            LblDocente.Size = new Size(411, 20);
            LblDocente.TabIndex = 18;
            LblDocente.Text = "Ingrese docente:";
            LblDocente.TextAlign = ContentAlignment.BottomCenter;
            // 
            // LblSemestre
            // 
            LblSemestre.Anchor = AnchorStyles.Bottom;
            LblSemestre.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblSemestre.ForeColor = Color.Black;
            LblSemestre.Location = new Point(2, 7);
            LblSemestre.Margin = new Padding(2, 0, 2, 0);
            LblSemestre.Name = "LblSemestre";
            LblSemestre.Size = new Size(411, 20);
            LblSemestre.TabIndex = 8;
            LblSemestre.Text = "Semestre:";
            LblSemestre.TextAlign = ContentAlignment.BottomCenter;
            // 
            // LblAsignatura
            // 
            LblAsignatura.Anchor = AnchorStyles.Bottom;
            LblAsignatura.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblAsignatura.ForeColor = Color.Black;
            LblAsignatura.Location = new Point(2, 61);
            LblAsignatura.Margin = new Padding(2, 0, 2, 0);
            LblAsignatura.Name = "LblAsignatura";
            LblAsignatura.Size = new Size(411, 20);
            LblAsignatura.TabIndex = 9;
            LblAsignatura.Text = "Asignatura:";
            LblAsignatura.TextAlign = ContentAlignment.BottomCenter;
            // 
            // LblSeccion
            // 
            LblSeccion.Anchor = AnchorStyles.Bottom;
            LblSeccion.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblSeccion.ForeColor = Color.Black;
            LblSeccion.Location = new Point(2, 169);
            LblSeccion.Margin = new Padding(2, 0, 2, 0);
            LblSeccion.Name = "LblSeccion";
            LblSeccion.Size = new Size(411, 20);
            LblSeccion.TabIndex = 10;
            LblSeccion.Text = "Sección:";
            LblSeccion.TextAlign = ContentAlignment.BottomCenter;
            // 
            // CmbDocente
            // 
            CmbDocente.Anchor = AnchorStyles.None;
            CmbDocente.BackColor = Color.White;
            CmbDocente.Cursor = Cursors.Hand;
            CmbDocente.DropDownStyle = ComboBoxStyle.DropDownList;
            CmbDocente.ForeColor = Color.Black;
            CmbDocente.FormattingEnabled = true;
            CmbDocente.Location = new Point(131, 137);
            CmbDocente.Margin = new Padding(2);
            CmbDocente.Name = "CmbDocente";
            CmbDocente.Size = new Size(154, 23);
            CmbDocente.TabIndex = 17;
            // 
            // TxtSemestre
            // 
            TxtSemestre.Anchor = AnchorStyles.None;
            TxtSemestre.Enabled = false;
            TxtSemestre.Location = new Point(131, 29);
            TxtSemestre.Margin = new Padding(3, 2, 3, 2);
            TxtSemestre.Name = "TxtSemestre";
            TxtSemestre.Size = new Size(154, 23);
            TxtSemestre.TabIndex = 19;
            // 
            // BtnConfirmar
            // 
            BtnConfirmar.Anchor = AnchorStyles.Top;
            BtnConfirmar.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom1;
            BtnConfirmar.Cursor = Cursors.Hand;
            BtnConfirmar.Location = new Point(140, 289);
            BtnConfirmar.Margin = new Padding(2);
            BtnConfirmar.Name = "BtnConfirmar";
            BtnConfirmar.OverrideDefault.Back.Color1 = Color.FromArgb(85, 184, 248);
            BtnConfirmar.OverrideDefault.Back.Color2 = Color.FromArgb(29, 62, 175);
            BtnConfirmar.PaletteMode = Krypton.Toolkit.PaletteMode.ProfessionalSystem;
            BtnConfirmar.Size = new Size(140, 25);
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
            // LblEstado
            // 
            LblEstado.Anchor = AnchorStyles.None;
            LblEstado.AutoSize = true;
            LblEstado.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblEstado.ForeColor = Color.Black;
            LblEstado.Location = new Point(186, 264);
            LblEstado.Margin = new Padding(2, 0, 2, 0);
            LblEstado.Name = "LblEstado";
            LblEstado.Size = new Size(47, 15);
            LblEstado.TabIndex = 12;
            LblEstado.Text = "label1";
            LblEstado.TextAlign = ContentAlignment.MiddleCenter;
            LblEstado.Visible = false;
            // 
            // ErrValidar
            // 
            ErrValidar.ContainerControl = this;
            // 
            // EditarAsignaturas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(TlpPrincipal);
            Margin = new Padding(2);
            Name = "EditarAsignaturas";
            Size = new Size(420, 333);
            Load += EditarAsignaturas_Load;
            TlpPrincipal.ResumeLayout(false);
            TlpPrincipal.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)PnlSuperior).EndInit();
            PnlSuperior.ResumeLayout(false);
            PnlSuperior.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)PnlContenedor).EndInit();
            PnlContenedor.ResumeLayout(false);
            PnlContenedor.PerformLayout();
            TlpContenedorDeCampos.ResumeLayout(false);
            TlpContenedorDeCampos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ErrValidar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel TlpPrincipal;
        private Krypton.Toolkit.KryptonPanel PnlSuperior;
        private Label LblTitulo;
        private Krypton.Toolkit.KryptonPanel PnlContenedor;
        private TableLayoutPanel TlpContenedorDeCampos;
        private Label LblSemestre;
        private Label LblSeccion;
        private Label LblAsignatura;
        private Krypton.Toolkit.KryptonButton BtnConfirmar;
        private Label LblEstado;
        private Button BtnParaVolver;
        private ErrorProvider ErrValidar;
        private Label LblDocente;
        private ComboBox CmbDocente;
        private TextBox TxtSemestre;
        private TextBox TxtSeccion;
        private TextBox TxtAsignatura;
    }
}
