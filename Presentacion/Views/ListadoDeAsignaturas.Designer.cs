namespace Presentacion.Views
{
    partial class ListadoDeAsignaturas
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ListadoDeAsignaturas));
            TlpPrincipal = new TableLayoutPanel();
            DgvAsignaturas = new DataGridView();
            ColSemestre = new DataGridViewTextBoxColumn();
            ColSeccion = new DataGridViewTextBoxColumn();
            ColAsignatura = new DataGridViewTextBoxColumn();
            ColDocenteAsignado = new DataGridViewTextBoxColumn();
            ColUsuario = new DataGridViewTextBoxColumn();
            PnlSuperior = new Krypton.Toolkit.KryptonPanel();
            PicLogo = new PictureBox();
            LblTitulo = new Label();
            PnlBotones = new Panel();
            BtnEliminar = new Button();
            BtnEditar = new Button();
            TlpPrincipal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DgvAsignaturas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PnlSuperior).BeginInit();
            PnlSuperior.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)PicLogo).BeginInit();
            PnlBotones.SuspendLayout();
            SuspendLayout();
            // 
            // TlpPrincipal
            // 
            TlpPrincipal.AutoScroll = true;
            TlpPrincipal.ColumnCount = 1;
            TlpPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            TlpPrincipal.Controls.Add(DgvAsignaturas, 0, 2);
            TlpPrincipal.Controls.Add(PnlSuperior, 0, 0);
            TlpPrincipal.Controls.Add(PnlBotones, 0, 3);
            TlpPrincipal.Dock = DockStyle.Fill;
            TlpPrincipal.Location = new Point(7, 6);
            TlpPrincipal.Margin = new Padding(2);
            TlpPrincipal.Name = "TlpPrincipal";
            TlpPrincipal.RowCount = 4;
            TlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 61F));
            TlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 10F));
            TlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 70F));
            TlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 30F));
            TlpPrincipal.Size = new Size(291, 354);
            TlpPrincipal.TabIndex = 1;
            // 
            // DgvAsignaturas
            // 
            DgvAsignaturas.AllowUserToAddRows = false;
            DgvAsignaturas.AllowUserToDeleteRows = false;
            DgvAsignaturas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DgvAsignaturas.BackgroundColor = Color.AliceBlue;
            DgvAsignaturas.BorderStyle = BorderStyle.Fixed3D;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(1, 0, 138);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(1, 0, 138);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            DgvAsignaturas.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            DgvAsignaturas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DgvAsignaturas.Columns.AddRange(new DataGridViewColumn[] { ColSemestre, ColSeccion, ColAsignatura, ColDocenteAsignado, ColUsuario });
            DgvAsignaturas.Dock = DockStyle.Fill;
            DgvAsignaturas.EnableHeadersVisualStyles = false;
            DgvAsignaturas.GridColor = Color.White;
            DgvAsignaturas.Location = new Point(2, 73);
            DgvAsignaturas.Margin = new Padding(2);
            DgvAsignaturas.MultiSelect = false;
            DgvAsignaturas.Name = "DgvAsignaturas";
            DgvAsignaturas.ReadOnly = true;
            DgvAsignaturas.RowHeadersVisible = false;
            DgvAsignaturas.RowHeadersWidth = 62;
            DgvAsignaturas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DgvAsignaturas.Size = new Size(287, 194);
            DgvAsignaturas.TabIndex = 2;
            DgvAsignaturas.CellClick += DgvAsignaturas_CellClick;
            // 
            // ColSemestre
            // 
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.AliceBlue;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = Color.LightGray;
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            ColSemestre.DefaultCellStyle = dataGridViewCellStyle2;
            ColSemestre.HeaderText = "Semestre";
            ColSemestre.MinimumWidth = 90;
            ColSemestre.Name = "ColSemestre";
            ColSemestre.ReadOnly = true;
            // 
            // ColSeccion
            // 
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.AliceBlue;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = Color.LightGray;
            dataGridViewCellStyle3.SelectionForeColor = Color.Black;
            ColSeccion.DefaultCellStyle = dataGridViewCellStyle3;
            ColSeccion.HeaderText = "Sección";
            ColSeccion.MinimumWidth = 90;
            ColSeccion.Name = "ColSeccion";
            ColSeccion.ReadOnly = true;
            // 
            // ColAsignatura
            // 
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.AliceBlue;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.ForeColor = Color.Black;
            dataGridViewCellStyle4.SelectionBackColor = Color.LightGray;
            dataGridViewCellStyle4.SelectionForeColor = Color.Black;
            ColAsignatura.DefaultCellStyle = dataGridViewCellStyle4;
            ColAsignatura.HeaderText = "Asignatura";
            ColAsignatura.MinimumWidth = 90;
            ColAsignatura.Name = "ColAsignatura";
            ColAsignatura.ReadOnly = true;
            // 
            // ColDocenteAsignado
            // 
            dataGridViewCellStyle5.BackColor = Color.AliceBlue;
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle5.ForeColor = Color.Black;
            dataGridViewCellStyle5.SelectionBackColor = Color.LightGray;
            dataGridViewCellStyle5.SelectionForeColor = Color.Black;
            ColDocenteAsignado.DefaultCellStyle = dataGridViewCellStyle5;
            ColDocenteAsignado.HeaderText = "Docente";
            ColDocenteAsignado.MinimumWidth = 90;
            ColDocenteAsignado.Name = "ColDocenteAsignado";
            ColDocenteAsignado.ReadOnly = true;
            // 
            // ColUsuario
            // 
            dataGridViewCellStyle6.BackColor = Color.AliceBlue;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            dataGridViewCellStyle6.ForeColor = Color.Black;
            dataGridViewCellStyle6.SelectionBackColor = Color.LightGray;
            dataGridViewCellStyle6.SelectionForeColor = Color.Black;
            ColUsuario.DefaultCellStyle = dataGridViewCellStyle6;
            ColUsuario.HeaderText = "Asignado por";
            ColUsuario.MinimumWidth = 135;
            ColUsuario.Name = "ColUsuario";
            ColUsuario.ReadOnly = true;
            // 
            // PnlSuperior
            // 
            PnlSuperior.Controls.Add(PicLogo);
            PnlSuperior.Controls.Add(LblTitulo);
            PnlSuperior.Dock = DockStyle.Top;
            PnlSuperior.Location = new Point(2, 2);
            PnlSuperior.Margin = new Padding(2);
            PnlSuperior.Name = "PnlSuperior";
            PnlSuperior.Size = new Size(287, 56);
            PnlSuperior.StateCommon.Color1 = Color.FromArgb(1, 0, 138);
            PnlSuperior.StateCommon.Color2 = Color.Blue;
            PnlSuperior.StateCommon.ColorAngle = -160F;
            PnlSuperior.StateCommon.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Dashed;
            PnlSuperior.TabIndex = 2;
            // 
            // PicLogo
            // 
            PicLogo.BackColor = Color.Transparent;
            PicLogo.Image = Properties.Resources.logo_2;
            PicLogo.Location = new Point(25, 0);
            PicLogo.Margin = new Padding(3, 2, 3, 2);
            PicLogo.Name = "PicLogo";
            PicLogo.Size = new Size(56, 56);
            PicLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            PicLogo.TabIndex = 6;
            PicLogo.TabStop = false;
            // 
            // LblTitulo
            // 
            LblTitulo.Anchor = AnchorStyles.Left;
            LblTitulo.AutoSize = true;
            LblTitulo.BackColor = Color.Transparent;
            LblTitulo.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblTitulo.ForeColor = Color.White;
            LblTitulo.Location = new Point(91, 16);
            LblTitulo.Margin = new Padding(2, 0, 2, 0);
            LblTitulo.Name = "LblTitulo";
            LblTitulo.Size = new Size(182, 21);
            LblTitulo.TabIndex = 1;
            LblTitulo.Text = "Listado de Asignaturas";
            // 
            // PnlBotones
            // 
            PnlBotones.AutoSize = true;
            PnlBotones.Controls.Add(BtnEliminar);
            PnlBotones.Controls.Add(BtnEditar);
            PnlBotones.Dock = DockStyle.Fill;
            PnlBotones.Location = new Point(2, 271);
            PnlBotones.Margin = new Padding(2);
            PnlBotones.Name = "PnlBotones";
            PnlBotones.Padding = new Padding(7, 6, 7, 6);
            PnlBotones.Size = new Size(287, 81);
            PnlBotones.TabIndex = 3;
            // 
            // BtnEliminar
            // 
            BtnEliminar.Anchor = AnchorStyles.None;
            BtnEliminar.BackColor = Color.FromArgb(1, 0, 138);
            BtnEliminar.Cursor = Cursors.Hand;
            BtnEliminar.FlatAppearance.BorderSize = 0;
            BtnEliminar.FlatStyle = FlatStyle.Flat;
            BtnEliminar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnEliminar.ForeColor = Color.White;
            BtnEliminar.Image = (Image)resources.GetObject("BtnEliminar.Image");
            BtnEliminar.ImageAlign = ContentAlignment.MiddleLeft;
            BtnEliminar.Location = new Point(13, 24);
            BtnEliminar.Margin = new Padding(2);
            BtnEliminar.Name = "BtnEliminar";
            BtnEliminar.Padding = new Padding(12, 0, 1, 0);
            BtnEliminar.Size = new Size(111, 38);
            BtnEliminar.TabIndex = 7;
            BtnEliminar.Text = "   Eliminar";
            BtnEliminar.UseVisualStyleBackColor = false;
            BtnEliminar.Click += BtnEliminar_Click;
            // 
            // BtnEditar
            // 
            BtnEditar.Anchor = AnchorStyles.None;
            BtnEditar.BackColor = Color.FromArgb(1, 0, 138);
            BtnEditar.Cursor = Cursors.Hand;
            BtnEditar.FlatAppearance.BorderSize = 0;
            BtnEditar.FlatStyle = FlatStyle.Flat;
            BtnEditar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnEditar.ForeColor = Color.White;
            BtnEditar.Image = (Image)resources.GetObject("BtnEditar.Image");
            BtnEditar.ImageAlign = ContentAlignment.MiddleLeft;
            BtnEditar.Location = new Point(158, 24);
            BtnEditar.Margin = new Padding(2);
            BtnEditar.Name = "BtnEditar";
            BtnEditar.Padding = new Padding(15, 0, 1, 0);
            BtnEditar.Size = new Size(111, 38);
            BtnEditar.TabIndex = 6;
            BtnEditar.Text = " Editar";
            BtnEditar.UseVisualStyleBackColor = false;
            BtnEditar.Click += BtnEditar_Click;
            // 
            // ListadoDeAsignaturas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(TlpPrincipal);
            Margin = new Padding(2);
            Name = "ListadoDeAsignaturas";
            Padding = new Padding(7, 6, 7, 6);
            Size = new Size(305, 366);
            Load += ListadoDeAsignaturas_Load;
            TlpPrincipal.ResumeLayout(false);
            TlpPrincipal.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DgvAsignaturas).EndInit();
            ((System.ComponentModel.ISupportInitialize)PnlSuperior).EndInit();
            PnlSuperior.ResumeLayout(false);
            PnlSuperior.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)PicLogo).EndInit();
            PnlBotones.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel TlpPrincipal;
        private DataGridView DgvAsignaturas;
        private Krypton.Toolkit.KryptonPanel PnlSuperior;
        private Label LblTitulo;
        private Panel PnlBotones;
        private Button BtnEliminar;
        private Button BtnEditar;
        private PictureBox PicLogo;
        private DataGridViewTextBoxColumn ColSemestre;
        private DataGridViewTextBoxColumn ColSeccion;
        private DataGridViewTextBoxColumn ColAsignatura;
        private DataGridViewTextBoxColumn ColDocenteAsignado;
        private DataGridViewTextBoxColumn ColUsuario;
    }
}
