namespace Presentacion.Views
{
    partial class ListadoDeDocentes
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ListadoDeDocentes));
            TlpPrincipal = new TableLayoutPanel();
            DgvDocentes = new DataGridView();
            ColCedula = new DataGridViewTextBoxColumn();
            ColNombres = new DataGridViewTextBoxColumn();
            ColApellidos = new DataGridViewTextBoxColumn();
            ColAsignatura = new DataGridViewTextBoxColumn();
            PnlSuperior = new Krypton.Toolkit.KryptonPanel();
            PicLogo = new PictureBox();
            LblTitulo = new Label();
            PnlBotones = new Panel();
            BtnEliminar = new Button();
            BtnEditar = new Button();
            TlpPrincipal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DgvDocentes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PnlSuperior).BeginInit();
            PnlSuperior.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)PicLogo).BeginInit();
            PnlBotones.SuspendLayout();
            SuspendLayout();
            // 
            // TlpPrincipal
            // 
            TlpPrincipal.AutoScroll = true;
            TlpPrincipal.AutoSize = true;
            TlpPrincipal.ColumnCount = 1;
            TlpPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            TlpPrincipal.Controls.Add(DgvDocentes, 0, 2);
            TlpPrincipal.Controls.Add(PnlSuperior, 0, 0);
            TlpPrincipal.Controls.Add(PnlBotones, 0, 3);
            TlpPrincipal.Dock = DockStyle.Fill;
            TlpPrincipal.Location = new Point(7, 6);
            TlpPrincipal.Margin = new Padding(2);
            TlpPrincipal.Name = "TlpPrincipal";
            TlpPrincipal.RowCount = 4;
            TlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
            TlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 14F));
            TlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 70F));
            TlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 30F));
            TlpPrincipal.Size = new Size(291, 361);
            TlpPrincipal.TabIndex = 0;
            // 
            // DgvDocentes
            // 
            DgvDocentes.AllowUserToAddRows = false;
            DgvDocentes.AllowUserToDeleteRows = false;
            DgvDocentes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DgvDocentes.BackgroundColor = Color.AliceBlue;
            DgvDocentes.BorderStyle = BorderStyle.Fixed3D;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(1, 0, 138);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(1, 0, 138);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            DgvDocentes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            DgvDocentes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DgvDocentes.Columns.AddRange(new DataGridViewColumn[] { ColCedula, ColNombres, ColApellidos, ColAsignatura });
            DgvDocentes.Dock = DockStyle.Fill;
            DgvDocentes.EnableHeadersVisualStyles = false;
            DgvDocentes.GridColor = Color.White;
            DgvDocentes.Location = new Point(3, 78);
            DgvDocentes.Margin = new Padding(3, 2, 3, 2);
            DgvDocentes.MultiSelect = false;
            DgvDocentes.Name = "DgvDocentes";
            DgvDocentes.ReadOnly = true;
            DgvDocentes.RowHeadersVisible = false;
            DgvDocentes.RowHeadersWidth = 62;
            DgvDocentes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DgvDocentes.Size = new Size(285, 195);
            DgvDocentes.TabIndex = 2;
            DgvDocentes.CellClick += DgvDocentes_CellClick;
            // 
            // ColCedula
            // 
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.AliceBlue;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = Color.LightGray;
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            ColCedula.DefaultCellStyle = dataGridViewCellStyle2;
            ColCedula.HeaderText = "Cédula";
            ColCedula.MinimumWidth = 90;
            ColCedula.Name = "ColCedula";
            ColCedula.ReadOnly = true;
            // 
            // ColNombres
            // 
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.AliceBlue;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = Color.LightGray;
            dataGridViewCellStyle3.SelectionForeColor = Color.Black;
            ColNombres.DefaultCellStyle = dataGridViewCellStyle3;
            ColNombres.HeaderText = "Nombres";
            ColNombres.MinimumWidth = 90;
            ColNombres.Name = "ColNombres";
            ColNombres.ReadOnly = true;
            // 
            // ColApellidos
            // 
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.AliceBlue;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.ForeColor = Color.Black;
            dataGridViewCellStyle4.SelectionBackColor = Color.LightGray;
            dataGridViewCellStyle4.SelectionForeColor = Color.Black;
            ColApellidos.DefaultCellStyle = dataGridViewCellStyle4;
            ColApellidos.HeaderText = "Apellidos";
            ColApellidos.MinimumWidth = 90;
            ColApellidos.Name = "ColApellidos";
            ColApellidos.ReadOnly = true;
            // 
            // ColAsignatura
            // 
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.AliceBlue;
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle5.ForeColor = Color.Black;
            dataGridViewCellStyle5.SelectionBackColor = Color.LightGray;
            dataGridViewCellStyle5.SelectionForeColor = Color.Black;
            ColAsignatura.DefaultCellStyle = dataGridViewCellStyle5;
            ColAsignatura.HeaderText = "Asignaturas";
            ColAsignatura.MinimumWidth = 90;
            ColAsignatura.Name = "ColAsignatura";
            ColAsignatura.ReadOnly = true;
            // 
            // PnlSuperior
            // 
            PnlSuperior.Controls.Add(PicLogo);
            PnlSuperior.Controls.Add(LblTitulo);
            PnlSuperior.Dock = DockStyle.Top;
            PnlSuperior.Location = new Point(2, 2);
            PnlSuperior.Margin = new Padding(2);
            PnlSuperior.Name = "PnlSuperior";
            PnlSuperior.Size = new Size(287, 58);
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
            PicLogo.Location = new Point(25, 2);
            PicLogo.Margin = new Padding(3, 2, 3, 2);
            PicLogo.Name = "PicLogo";
            PicLogo.Size = new Size(56, 56);
            PicLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            PicLogo.TabIndex = 5;
            PicLogo.TabStop = false;
            // 
            // LblTitulo
            // 
            LblTitulo.Anchor = AnchorStyles.Left;
            LblTitulo.AutoSize = true;
            LblTitulo.BackColor = Color.Transparent;
            LblTitulo.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblTitulo.ForeColor = Color.White;
            LblTitulo.Location = new Point(89, 19);
            LblTitulo.Margin = new Padding(2, 0, 2, 0);
            LblTitulo.Name = "LblTitulo";
            LblTitulo.Size = new Size(226, 21);
            LblTitulo.TabIndex = 1;
            LblTitulo.Text = "Listado de Personal Docente";
            // 
            // PnlBotones
            // 
            PnlBotones.AutoSize = true;
            PnlBotones.Controls.Add(BtnEliminar);
            PnlBotones.Controls.Add(BtnEditar);
            PnlBotones.Dock = DockStyle.Fill;
            PnlBotones.Location = new Point(2, 277);
            PnlBotones.Margin = new Padding(2);
            PnlBotones.Name = "PnlBotones";
            PnlBotones.Padding = new Padding(7, 6, 7, 6);
            PnlBotones.Size = new Size(287, 82);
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
            BtnEliminar.Location = new Point(15, 24);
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
            BtnEditar.Location = new Point(160, 24);
            BtnEditar.Margin = new Padding(2);
            BtnEditar.Name = "BtnEditar";
            BtnEditar.Padding = new Padding(15, 0, 1, 0);
            BtnEditar.Size = new Size(111, 38);
            BtnEditar.TabIndex = 6;
            BtnEditar.Text = "  Editar";
            BtnEditar.UseVisualStyleBackColor = false;
            BtnEditar.Click += BtnEditar_Click;
            // 
            // ListadoDeDocentes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.White;
            Controls.Add(TlpPrincipal);
            DoubleBuffered = true;
            Margin = new Padding(2);
            Name = "ListadoDeDocentes";
            Padding = new Padding(7, 6, 7, 6);
            Size = new Size(305, 373);
            Load += ListadoDeDocentes_Load;
            TlpPrincipal.ResumeLayout(false);
            TlpPrincipal.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DgvDocentes).EndInit();
            ((System.ComponentModel.ISupportInitialize)PnlSuperior).EndInit();
            PnlSuperior.ResumeLayout(false);
            PnlSuperior.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)PicLogo).EndInit();
            PnlBotones.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel TlpPrincipal;
        private Krypton.Toolkit.KryptonPanel PnlSuperior;
        private Label LblTitulo;
        private DataGridView DgvDocentes;
        private Panel PnlBotones;
        private Button BtnEditar;
        private Button BtnEliminar;
        private PictureBox PicLogo;
        private DataGridViewTextBoxColumn ColCedula;
        private DataGridViewTextBoxColumn ColNombres;
        private DataGridViewTextBoxColumn ColApellidos;
        private DataGridViewTextBoxColumn ColAsignatura;
    }
}
