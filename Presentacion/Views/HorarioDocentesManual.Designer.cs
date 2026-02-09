namespace Presentacion.Views
{
    partial class HorarioDocentesManual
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
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            TlpPrincipal = new TableLayoutPanel();
            PnlSuperior = new Krypton.Toolkit.KryptonPanel();
            LblModoManual = new Label();
            PicLogo = new PictureBox();
            LblTitulo = new Label();
            PnlContenedor = new Panel();
            PnlBotones = new Panel();
            BtnFinalizar = new Button();
            BtnAgregar = new Button();
            BtnEliminar = new Button();
            BtnExcel = new Krypton.Toolkit.KryptonButton();
            BtnPDF = new Krypton.Toolkit.KryptonButton();
            DgvHorario = new DataGridView();
            ColHora = new DataGridViewTextBoxColumn();
            ColLunes = new DataGridViewTextBoxColumn();
            ColMartes = new DataGridViewTextBoxColumn();
            ColMiercoles = new DataGridViewTextBoxColumn();
            ColJueves = new DataGridViewTextBoxColumn();
            ColViernes = new DataGridViewTextBoxColumn();
            ColSabado = new DataGridViewTextBoxColumn();
            TlpHorario = new TableLayoutPanel();
            LblHorarioDeClases = new Label();
            TlpCampos = new TableLayoutPanel();
            LblSemestre = new Label();
            CmbSemestre = new ComboBox();
            LblSeccion = new Label();
            CmbSeccion = new ComboBox();
            LblAsignatura = new Label();
            CmbAsignatura = new ComboBox();
            LblHoraInicio = new Label();
            CmbHoraInicio = new ComboBox();
            LblHoraFin = new Label();
            CmbHoraFin = new ComboBox();
            LblDocenteInfo = new Label();
            TlpPrincipal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)PnlSuperior).BeginInit();
            PnlSuperior.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)PicLogo).BeginInit();
            PnlContenedor.SuspendLayout();
            PnlBotones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DgvHorario).BeginInit();
            TlpHorario.SuspendLayout();
            TlpCampos.SuspendLayout();
            SuspendLayout();
            // 
            // TlpPrincipal
            // 
            TlpPrincipal.AutoScroll = true;
            TlpPrincipal.AutoSize = true;
            TlpPrincipal.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            TlpPrincipal.BackColor = Color.White;
            TlpPrincipal.ColumnCount = 1;
            TlpPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            TlpPrincipal.Controls.Add(PnlSuperior, 0, 0);
            TlpPrincipal.Controls.Add(PnlContenedor, 0, 2);
            TlpPrincipal.Dock = DockStyle.Fill;
            TlpPrincipal.Location = new Point(0, 0);
            TlpPrincipal.Name = "TlpPrincipal";
            TlpPrincipal.Padding = new Padding(10, 11, 10, 11);
            TlpPrincipal.RowCount = 3;
            TlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 79F));
            TlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 15F));
            TlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 79.3249F));
            TlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            TlpPrincipal.Size = new Size(915, 815);
            TlpPrincipal.TabIndex = 0;
            // 
            // PnlSuperior
            // 
            PnlSuperior.Controls.Add(LblModoManual);
            PnlSuperior.Controls.Add(PicLogo);
            PnlSuperior.Controls.Add(LblTitulo);
            PnlSuperior.Dock = DockStyle.Top;
            PnlSuperior.Location = new Point(12, 14);
            PnlSuperior.Margin = new Padding(2, 3, 2, 3);
            PnlSuperior.Name = "PnlSuperior";
            PnlSuperior.Size = new Size(891, 73);
            PnlSuperior.StateCommon.Color1 = Color.FromArgb(1, 0, 138);
            PnlSuperior.StateCommon.Color2 = Color.Blue;
            PnlSuperior.StateCommon.ColorAngle = -160F;
            PnlSuperior.StateCommon.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Dashed;
            PnlSuperior.TabIndex = 3;
            // 
            // LblModoManual
            // 
            LblModoManual.Anchor = AnchorStyles.Left;
            LblModoManual.AutoSize = true;
            LblModoManual.BackColor = Color.Transparent;
            LblModoManual.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblModoManual.ForeColor = Color.Lime;
            LblModoManual.Location = new Point(107, 45);
            LblModoManual.Margin = new Padding(2, 0, 2, 0);
            LblModoManual.Name = "LblModoManual";
            LblModoManual.Size = new Size(181, 17);
            LblModoManual.TabIndex = 9;
            LblModoManual.Text = "MODO MANUAL DOCENTES";
            // 
            // PicLogo
            // 
            PicLogo.BackColor = Color.Transparent;
            PicLogo.Image = Properties.Resources.logo_2;
            PicLogo.Location = new Point(27, 0);
            PicLogo.Name = "PicLogo";
            PicLogo.Size = new Size(64, 75);
            PicLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            PicLogo.TabIndex = 7;
            PicLogo.TabStop = false;
            // 
            // LblTitulo
            // 
            LblTitulo.Anchor = AnchorStyles.Left;
            LblTitulo.AutoSize = true;
            LblTitulo.BackColor = Color.Transparent;
            LblTitulo.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblTitulo.ForeColor = Color.White;
            LblTitulo.Location = new Point(101, 12);
            LblTitulo.Margin = new Padding(2, 0, 2, 0);
            LblTitulo.Name = "LblTitulo";
            LblTitulo.Size = new Size(317, 25);
            LblTitulo.TabIndex = 1;
            LblTitulo.Text = "Creación de Horarios para Docentes\r\n";
            // 
            // PnlContenedor
            // 
            PnlContenedor.AutoSize = true;
            PnlContenedor.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            PnlContenedor.BackColor = Color.White;
            PnlContenedor.Controls.Add(PnlBotones);
            PnlContenedor.Controls.Add(DgvHorario);
            PnlContenedor.Controls.Add(TlpHorario);
            PnlContenedor.Controls.Add(TlpCampos);
            PnlContenedor.Dock = DockStyle.Fill;
            PnlContenedor.Location = new Point(13, 108);
            PnlContenedor.Name = "PnlContenedor";
            PnlContenedor.Padding = new Padding(8);
            PnlContenedor.Size = new Size(889, 693);
            PnlContenedor.TabIndex = 4;
            // 
            // PnlBotones
            // 
            PnlBotones.AutoSize = true;
            PnlBotones.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            PnlBotones.Controls.Add(BtnFinalizar);
            PnlBotones.Controls.Add(BtnAgregar);
            PnlBotones.Controls.Add(BtnEliminar);
            PnlBotones.Controls.Add(BtnExcel);
            PnlBotones.Controls.Add(BtnPDF);
            PnlBotones.Dock = DockStyle.Top;
            PnlBotones.Location = new Point(8, 589);
            PnlBotones.Name = "PnlBotones";
            PnlBotones.Size = new Size(873, 61);
            PnlBotones.TabIndex = 2;
            // 
            // BtnFinalizar
            // 
            BtnFinalizar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnFinalizar.BackColor = Color.FromArgb(1, 0, 138);
            BtnFinalizar.Cursor = Cursors.Hand;
            BtnFinalizar.FlatAppearance.BorderSize = 0;
            BtnFinalizar.FlatStyle = FlatStyle.Flat;
            BtnFinalizar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnFinalizar.ForeColor = Color.White;
            BtnFinalizar.ImageAlign = ContentAlignment.MiddleLeft;
            BtnFinalizar.Location = new Point(743, 17);
            BtnFinalizar.Margin = new Padding(2, 3, 2, 3);
            BtnFinalizar.Name = "BtnFinalizar";
            BtnFinalizar.Size = new Size(127, 41);
            BtnFinalizar.TabIndex = 19;
            BtnFinalizar.Text = "Finalizar";
            BtnFinalizar.UseVisualStyleBackColor = false;
            BtnFinalizar.Click += BtnFinalizar_Click;
            // 
            // BtnAgregar
            // 
            BtnAgregar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnAgregar.BackColor = Color.FromArgb(1, 0, 138);
            BtnAgregar.Cursor = Cursors.Hand;
            BtnAgregar.FlatAppearance.BorderSize = 0;
            BtnAgregar.FlatStyle = FlatStyle.Flat;
            BtnAgregar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnAgregar.ForeColor = Color.White;
            BtnAgregar.ImageAlign = ContentAlignment.MiddleLeft;
            BtnAgregar.Location = new Point(593, 17);
            BtnAgregar.Margin = new Padding(2, 3, 2, 3);
            BtnAgregar.Name = "BtnAgregar";
            BtnAgregar.Size = new Size(127, 41);
            BtnAgregar.TabIndex = 18;
            BtnAgregar.Text = "Agregar";
            BtnAgregar.UseVisualStyleBackColor = false;
            BtnAgregar.Click += BtnAgregar_Click;
            // 
            // BtnEliminar
            // 
            BtnEliminar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnEliminar.BackColor = Color.FromArgb(1, 0, 138);
            BtnEliminar.Cursor = Cursors.Hand;
            BtnEliminar.FlatAppearance.BorderSize = 0;
            BtnEliminar.FlatStyle = FlatStyle.Flat;
            BtnEliminar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnEliminar.ForeColor = Color.White;
            BtnEliminar.ImageAlign = ContentAlignment.MiddleLeft;
            BtnEliminar.Location = new Point(443, 17);
            BtnEliminar.Margin = new Padding(2, 3, 2, 3);
            BtnEliminar.Name = "BtnEliminar";
            BtnEliminar.Size = new Size(127, 41);
            BtnEliminar.TabIndex = 17;
            BtnEliminar.Text = " Eliminar";
            BtnEliminar.UseVisualStyleBackColor = false;
            BtnEliminar.Click += BtnEliminar_Click;
            // 
            // BtnExcel
            // 
            BtnExcel.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom1;
            BtnExcel.Cursor = Cursors.Hand;
            BtnExcel.Location = new Point(3, 21);
            BtnExcel.Name = "BtnExcel";
            BtnExcel.OverrideDefault.Back.Color1 = Color.FromArgb(33, 115, 70);
            BtnExcel.OverrideDefault.Back.Color2 = Color.FromArgb(33, 115, 70);
            BtnExcel.PaletteMode = Krypton.Toolkit.PaletteMode.ProfessionalSystem;
            BtnExcel.Size = new Size(183, 34);
            BtnExcel.StateCommon.Back.Color1 = Color.FromArgb(0, 192, 0);
            BtnExcel.StateCommon.Back.Color2 = Color.FromArgb(0, 192, 0);
            BtnExcel.StateCommon.Border.Rounding = 11F;
            BtnExcel.StateCommon.Content.ShortText.Color1 = Color.White;
            BtnExcel.StateCommon.Content.ShortText.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Bold);
            BtnExcel.StatePressed.Back.Color1 = Color.Green;
            BtnExcel.StatePressed.Back.Color2 = Color.Green;
            BtnExcel.TabIndex = 15;
            BtnExcel.Values.DropDownArrowColor = Color.Empty;
            BtnExcel.Values.Text = "Excel";
            // 
            // BtnPDF
            // 
            BtnPDF.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom1;
            BtnPDF.Cursor = Cursors.Hand;
            BtnPDF.Location = new Point(211, 21);
            BtnPDF.Name = "BtnPDF";
            BtnPDF.OverrideDefault.Back.Color1 = Color.FromArgb(179, 11, 0);
            BtnPDF.OverrideDefault.Back.Color2 = Color.FromArgb(179, 11, 0);
            BtnPDF.PaletteMode = Krypton.Toolkit.PaletteMode.ProfessionalSystem;
            BtnPDF.Size = new Size(183, 34);
            BtnPDF.StateCommon.Back.Color1 = Color.FromArgb(179, 11, 0);
            BtnPDF.StateCommon.Back.Color2 = Color.FromArgb(179, 11, 0);
            BtnPDF.StateCommon.Border.Rounding = 11F;
            BtnPDF.StateCommon.Content.ShortText.Color1 = Color.White;
            BtnPDF.StateCommon.Content.ShortText.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Bold);
            BtnPDF.StatePressed.Back.Color1 = Color.Red;
            BtnPDF.StatePressed.Back.Color2 = Color.Red;
            BtnPDF.TabIndex = 16;
            BtnPDF.Values.DropDownArrowColor = Color.Empty;
            BtnPDF.Values.Text = "PDF";
            // 
            // DgvHorario
            // 
            DgvHorario.AllowUserToAddRows = false;
            DgvHorario.AllowUserToDeleteRows = false;
            DgvHorario.BackgroundColor = Color.AliceBlue;
            DgvHorario.BorderStyle = BorderStyle.Fixed3D;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(1, 0, 138);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(1, 0, 138);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            DgvHorario.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            DgvHorario.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DgvHorario.Columns.AddRange(new DataGridViewColumn[] { ColHora, ColLunes, ColMartes, ColMiercoles, ColJueves, ColViernes, ColSabado });
            DgvHorario.Dock = DockStyle.Top;
            DgvHorario.EnableHeadersVisualStyles = false;
            DgvHorario.GridColor = Color.White;
            DgvHorario.Location = new Point(8, 178);
            DgvHorario.MultiSelect = false;
            DgvHorario.Name = "DgvHorario";
            DgvHorario.ReadOnly = true;
            DgvHorario.RowHeadersVisible = false;
            DgvHorario.RowHeadersWidth = 51;
            DgvHorario.ScrollBars = ScrollBars.None;
            DgvHorario.SelectionMode = DataGridViewSelectionMode.CellSelect;
            DgvHorario.Size = new Size(873, 411);
            DgvHorario.TabIndex = 3;
            // 
            // ColHora
            // 
            dataGridViewCellStyle2.BackColor = Color.AliceBlue;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = Color.LightGray;
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            ColHora.DefaultCellStyle = dataGridViewCellStyle2;
            ColHora.HeaderText = "HORA";
            ColHora.MinimumWidth = 125;
            ColHora.Name = "ColHora";
            ColHora.ReadOnly = true;
            ColHora.Width = 125;
            // 
            // ColLunes
            // 
            ColLunes.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle3.BackColor = Color.AliceBlue;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = Color.LightGray;
            dataGridViewCellStyle3.SelectionForeColor = Color.Black;
            ColLunes.DefaultCellStyle = dataGridViewCellStyle3;
            ColLunes.HeaderText = "LUNES";
            ColLunes.MinimumWidth = 125;
            ColLunes.Name = "ColLunes";
            ColLunes.ReadOnly = true;
            // 
            // ColMartes
            // 
            ColMartes.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle4.BackColor = Color.AliceBlue;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.ForeColor = Color.Black;
            dataGridViewCellStyle4.SelectionBackColor = Color.LightGray;
            dataGridViewCellStyle4.SelectionForeColor = Color.Black;
            ColMartes.DefaultCellStyle = dataGridViewCellStyle4;
            ColMartes.HeaderText = "MARTES";
            ColMartes.MinimumWidth = 125;
            ColMartes.Name = "ColMartes";
            ColMartes.ReadOnly = true;
            // 
            // ColMiercoles
            // 
            ColMiercoles.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle5.BackColor = Color.AliceBlue;
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle5.ForeColor = Color.Black;
            dataGridViewCellStyle5.SelectionBackColor = Color.LightGray;
            dataGridViewCellStyle5.SelectionForeColor = Color.Black;
            ColMiercoles.DefaultCellStyle = dataGridViewCellStyle5;
            ColMiercoles.HeaderText = "MIÉRCOLES";
            ColMiercoles.MinimumWidth = 125;
            ColMiercoles.Name = "ColMiercoles";
            ColMiercoles.ReadOnly = true;
            // 
            // ColJueves
            // 
            ColJueves.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle6.BackColor = Color.AliceBlue;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle6.ForeColor = Color.Black;
            dataGridViewCellStyle6.SelectionBackColor = Color.LightGray;
            dataGridViewCellStyle6.SelectionForeColor = Color.Black;
            ColJueves.DefaultCellStyle = dataGridViewCellStyle6;
            ColJueves.HeaderText = "JUEVES";
            ColJueves.MinimumWidth = 125;
            ColJueves.Name = "ColJueves";
            ColJueves.ReadOnly = true;
            // 
            // ColViernes
            // 
            ColViernes.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle7.BackColor = Color.AliceBlue;
            dataGridViewCellStyle7.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle7.ForeColor = Color.Black;
            dataGridViewCellStyle7.SelectionBackColor = Color.LightGray;
            dataGridViewCellStyle7.SelectionForeColor = Color.Black;
            ColViernes.DefaultCellStyle = dataGridViewCellStyle7;
            ColViernes.HeaderText = "VIERNES";
            ColViernes.MinimumWidth = 125;
            ColViernes.Name = "ColViernes";
            ColViernes.ReadOnly = true;
            // 
            // ColSabado
            // 
            ColSabado.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle8.BackColor = Color.AliceBlue;
            dataGridViewCellStyle8.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle8.ForeColor = Color.Black;
            dataGridViewCellStyle8.SelectionBackColor = Color.LightGray;
            dataGridViewCellStyle8.SelectionForeColor = Color.Black;
            ColSabado.DefaultCellStyle = dataGridViewCellStyle8;
            ColSabado.HeaderText = "SÁBADO";
            ColSabado.MinimumWidth = 125;
            ColSabado.Name = "ColSabado";
            ColSabado.ReadOnly = true;
            // 
            // TlpHorario
            // 
            TlpHorario.AutoSize = true;
            TlpHorario.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            TlpHorario.ColumnCount = 1;
            TlpHorario.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            TlpHorario.Controls.Add(LblHorarioDeClases, 0, 1);
            TlpHorario.Dock = DockStyle.Top;
            TlpHorario.Location = new Point(8, 123);
            TlpHorario.Name = "TlpHorario";
            TlpHorario.RowCount = 3;
            TlpHorario.RowStyles.Add(new RowStyle(SizeType.Absolute, 15F));
            TlpHorario.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            TlpHorario.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            TlpHorario.Size = new Size(873, 55);
            TlpHorario.TabIndex = 1;
            // 
            // LblHorarioDeClases
            // 
            LblHorarioDeClases.Anchor = AnchorStyles.Top;
            LblHorarioDeClases.AutoSize = true;
            LblHorarioDeClases.BackColor = Color.Transparent;
            LblHorarioDeClases.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblHorarioDeClases.ForeColor = Color.Black;
            LblHorarioDeClases.Location = new Point(348, 15);
            LblHorarioDeClases.Margin = new Padding(2, 0, 2, 0);
            LblHorarioDeClases.Name = "LblHorarioDeClases";
            LblHorarioDeClases.Size = new Size(177, 28);
            LblHorarioDeClases.TabIndex = 2;
            LblHorarioDeClases.Text = "Horario de Clases";
            LblHorarioDeClases.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // TlpCampos
            // 
            TlpCampos.AutoSize = true;
            TlpCampos.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            TlpCampos.ColumnCount = 5;
            TlpCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            TlpCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            TlpCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            TlpCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            TlpCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            TlpCampos.Controls.Add(LblSemestre, 0, 0);
            TlpCampos.Controls.Add(CmbSemestre, 0, 1);
            TlpCampos.Controls.Add(LblSeccion, 1, 0);
            TlpCampos.Controls.Add(CmbSeccion, 1, 1);
            TlpCampos.Controls.Add(LblAsignatura, 2, 0);
            TlpCampos.Controls.Add(CmbAsignatura, 2, 1);
            TlpCampos.Controls.Add(LblHoraInicio, 3, 0);
            TlpCampos.Controls.Add(CmbHoraInicio, 3, 1);
            TlpCampos.Controls.Add(LblHoraFin, 4, 0);
            TlpCampos.Controls.Add(CmbHoraFin, 4, 1);
            TlpCampos.Controls.Add(LblDocenteInfo, 0, 2);
            TlpCampos.Dock = DockStyle.Top;
            TlpCampos.Location = new Point(8, 8);
            TlpCampos.Name = "TlpCampos";
            TlpCampos.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            TlpCampos.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            TlpCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 29F));
            TlpCampos.Size = new Size(873, 115);
            TlpCampos.TabIndex = 0;
            // 
            // LblSemestre
            // 
            LblSemestre.BackColor = Color.White;
            LblSemestre.Dock = DockStyle.Fill;
            LblSemestre.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblSemestre.ForeColor = Color.Black;
            LblSemestre.Location = new Point(3, 0);
            LblSemestre.Name = "LblSemestre";
            LblSemestre.Size = new Size(168, 43);
            LblSemestre.TabIndex = 0;
            LblSemestre.Text = "Semestre";
            LblSemestre.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // CmbSemestre
            // 
            CmbSemestre.BackColor = Color.White;
            CmbSemestre.Cursor = Cursors.Hand;
            CmbSemestre.Dock = DockStyle.Fill;
            CmbSemestre.DropDownStyle = ComboBoxStyle.DropDownList;
            CmbSemestre.FormattingEnabled = true;
            CmbSemestre.Items.AddRange(new object[] { "1", "2", "3", "4", "5", "6", "7", "8" });
            CmbSemestre.Location = new Point(3, 46);
            CmbSemestre.Name = "CmbSemestre";
            CmbSemestre.Size = new Size(168, 28);
            CmbSemestre.TabIndex = 5;
            CmbSemestre.SelectionChangeCommitted += CmbSemestre_SelectionChangeCommitted;
            // 
            // LblSeccion
            // 
            LblSeccion.BackColor = Color.White;
            LblSeccion.Dock = DockStyle.Fill;
            LblSeccion.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblSeccion.ForeColor = Color.Black;
            LblSeccion.Location = new Point(177, 0);
            LblSeccion.Name = "LblSeccion";
            LblSeccion.Size = new Size(168, 43);
            LblSeccion.TabIndex = 8;
            LblSeccion.Text = "Sección";
            LblSeccion.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // CmbSeccion
            // 
            CmbSeccion.BackColor = Color.White;
            CmbSeccion.Cursor = Cursors.Hand;
            CmbSeccion.Dock = DockStyle.Fill;
            CmbSeccion.DropDownStyle = ComboBoxStyle.DropDownList;
            CmbSeccion.Enabled = false;
            CmbSeccion.FormattingEnabled = true;
            CmbSeccion.Items.AddRange(new object[] { "D1", "D2", "D3", "D4" });
            CmbSeccion.Location = new Point(177, 46);
            CmbSeccion.Name = "CmbSeccion";
            CmbSeccion.Size = new Size(168, 28);
            CmbSeccion.TabIndex = 6;
            CmbSeccion.SelectionChangeCommitted += CmbSeccion_SelectionChangeCommitted;
            // 
            // LblAsignatura
            // 
            LblAsignatura.BackColor = Color.White;
            LblAsignatura.Dock = DockStyle.Fill;
            LblAsignatura.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblAsignatura.ForeColor = Color.Black;
            LblAsignatura.Location = new Point(351, 0);
            LblAsignatura.Name = "LblAsignatura";
            LblAsignatura.Size = new Size(168, 43);
            LblAsignatura.TabIndex = 2;
            LblAsignatura.Text = "Asignatura";
            LblAsignatura.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // CmbAsignatura
            // 
            CmbAsignatura.BackColor = Color.White;
            CmbAsignatura.Cursor = Cursors.Hand;
            CmbAsignatura.Dock = DockStyle.Fill;
            CmbAsignatura.DropDownStyle = ComboBoxStyle.DropDownList;
            CmbAsignatura.Enabled = false;
            CmbAsignatura.FormattingEnabled = true;
            CmbAsignatura.Location = new Point(351, 46);
            CmbAsignatura.Name = "CmbAsignatura";
            CmbAsignatura.Size = new Size(168, 28);
            CmbAsignatura.TabIndex = 7;
            // 
            // LblHoraInicio
            // 
            LblHoraInicio.BackColor = Color.White;
            LblHoraInicio.Dock = DockStyle.Fill;
            LblHoraInicio.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblHoraInicio.ForeColor = Color.Black;
            LblHoraInicio.Location = new Point(525, 0);
            LblHoraInicio.Name = "LblHoraInicio";
            LblHoraInicio.Size = new Size(168, 43);
            LblHoraInicio.TabIndex = 21;
            LblHoraInicio.Text = "Inicio";
            LblHoraInicio.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // CmbHoraInicio
            // 
            CmbHoraInicio.BackColor = Color.White;
            CmbHoraInicio.Cursor = Cursors.Hand;
            CmbHoraInicio.Dock = DockStyle.Fill;
            CmbHoraInicio.DropDownStyle = ComboBoxStyle.DropDownList;
            CmbHoraInicio.Enabled = false;
            CmbHoraInicio.FormattingEnabled = true;
            CmbHoraInicio.Location = new Point(525, 46);
            CmbHoraInicio.Name = "CmbHoraInicio";
            CmbHoraInicio.Size = new Size(168, 28);
            CmbHoraInicio.TabIndex = 20;
            // 
            // LblHoraFin
            // 
            LblHoraFin.BackColor = Color.White;
            LblHoraFin.Dock = DockStyle.Fill;
            LblHoraFin.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblHoraFin.ForeColor = Color.Black;
            LblHoraFin.Location = new Point(699, 0);
            LblHoraFin.Name = "LblHoraFin";
            LblHoraFin.Size = new Size(171, 43);
            LblHoraFin.TabIndex = 23;
            LblHoraFin.Text = "Fin";
            LblHoraFin.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // CmbHoraFin
            // 
            CmbHoraFin.BackColor = Color.White;
            CmbHoraFin.Cursor = Cursors.Hand;
            CmbHoraFin.Dock = DockStyle.Fill;
            CmbHoraFin.DropDownStyle = ComboBoxStyle.DropDownList;
            CmbHoraFin.Enabled = false;
            CmbHoraFin.FormattingEnabled = true;
            CmbHoraFin.Location = new Point(699, 46);
            CmbHoraFin.Name = "CmbHoraFin";
            CmbHoraFin.Size = new Size(171, 28);
            CmbHoraFin.TabIndex = 22;
            // 
            // LblDocenteInfo
            // 
            LblDocenteInfo.AutoSize = true;
            TlpCampos.SetColumnSpan(LblDocenteInfo, 5);
            LblDocenteInfo.Dock = DockStyle.Fill;
            LblDocenteInfo.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            LblDocenteInfo.ForeColor = Color.Blue;
            LblDocenteInfo.Location = new Point(3, 86);
            LblDocenteInfo.Name = "LblDocenteInfo";
            LblDocenteInfo.Size = new Size(867, 29);
            LblDocenteInfo.TabIndex = 24;
            LblDocenteInfo.Text = "Docente: --";
            LblDocenteInfo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // HorarioDocentesManual
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            AutoScrollMargin = new Size(15, 15);
            AutoScrollMinSize = new Size(900, 800);
            BackColor = Color.White;
            Controls.Add(TlpPrincipal);
            DoubleBuffered = true;
            Name = "HorarioDocentesManual";
            Size = new Size(668, 436);
            Load += HorarioDocentesManual_Load;
            TlpPrincipal.ResumeLayout(false);
            TlpPrincipal.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)PnlSuperior).EndInit();
            PnlSuperior.ResumeLayout(false);
            PnlSuperior.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)PicLogo).EndInit();
            PnlContenedor.ResumeLayout(false);
            PnlContenedor.PerformLayout();
            PnlBotones.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)DgvHorario).EndInit();
            TlpHorario.ResumeLayout(false);
            TlpHorario.PerformLayout();
            TlpCampos.ResumeLayout(false);
            TlpCampos.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel TlpPrincipal;
        private Krypton.Toolkit.KryptonPanel PnlSuperior;
        private System.Windows.Forms.Label LblTitulo;
        private System.Windows.Forms.Panel PnlContenedor;
        private System.Windows.Forms.Label LblAsignatura;
        private System.Windows.Forms.ComboBox CmbSemestre;
        private System.Windows.Forms.Label LblSemestre;
        private System.Windows.Forms.Label LblSeccion;
        private System.Windows.Forms.ComboBox CmbAsignatura;
        private System.Windows.Forms.ComboBox CmbSeccion;
        private System.Windows.Forms.TableLayoutPanel TlpCampos;
        private System.Windows.Forms.TableLayoutPanel TlpHorario;
        private System.Windows.Forms.Label LblHorarioDeClases;
        private System.Windows.Forms.DataGridView DgvHorario;
        private System.Windows.Forms.PictureBox PicLogo;
        private System.Windows.Forms.Panel PnlBotones;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColHora;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColLunes;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColMartes;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColMiercoles;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColJueves;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColViernes;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColSabado;
        private System.Windows.Forms.Label LblModoManual;
        private Krypton.Toolkit.KryptonButton BtnExcel;
        private Krypton.Toolkit.KryptonButton BtnPDF;
        private System.Windows.Forms.ComboBox CmbHoraInicio; // New
        private System.Windows.Forms.Label LblHoraInicio;    // New
        private System.Windows.Forms.ComboBox CmbHoraFin;    // New
        private System.Windows.Forms.Label LblHoraFin;       // New
        private System.Windows.Forms.Label LblDocenteInfo;   // New
        private Button BtnFinalizar;
        private Button BtnAgregar;
        private Button BtnEliminar;
    }
}
