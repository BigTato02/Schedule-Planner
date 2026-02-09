namespace Presentacion.Views
{
    partial class HorarioAsignaturasManual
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
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle11 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle12 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle13 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle14 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle15 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle16 = new DataGridViewCellStyle();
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
            TlpHorario = new TableLayoutPanel();
            LblHorarioDeClases = new Label();
            DgvHorario = new DataGridView();
            ColHora = new DataGridViewTextBoxColumn();
            ColLunes = new DataGridViewTextBoxColumn();
            ColMartes = new DataGridViewTextBoxColumn();
            ColMiercoles = new DataGridViewTextBoxColumn();
            ColJueves = new DataGridViewTextBoxColumn();
            ColViernes = new DataGridViewTextBoxColumn();
            ColSabado = new DataGridViewTextBoxColumn();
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
            TlpPrincipal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)PnlSuperior).BeginInit();
            PnlSuperior.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)PicLogo).BeginInit();
            PnlContenedor.SuspendLayout();
            PnlBotones.SuspendLayout();
            TlpHorario.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DgvHorario).BeginInit();
            TlpCampos.SuspendLayout();
            SuspendLayout();
            // 
            // TlpPrincipal
            // 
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
            LblModoManual.Size = new Size(110, 17);
            LblModoManual.TabIndex = 9;
            LblModoManual.Text = "MODO MANUAL";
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
            LblTitulo.Size = new Size(339, 25);
            LblTitulo.TabIndex = 1;
            LblTitulo.Text = "Creación de Horarios para Asignaturas\r\n";
            // 
            // PnlContenedor
            // 
            PnlContenedor.AutoSize = true;
            PnlContenedor.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            PnlContenedor.Controls.Add(PnlBotones);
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
            PnlBotones.Location = new Point(8, 576);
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
            BtnFinalizar.Location = new Point(740, 17);
            BtnFinalizar.Margin = new Padding(2, 3, 2, 3);
            BtnFinalizar.Name = "BtnFinalizar";
            BtnFinalizar.Size = new Size(127, 41);
            BtnFinalizar.TabIndex = 22;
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
            BtnAgregar.Location = new Point(590, 17);
            BtnAgregar.Margin = new Padding(2, 3, 2, 3);
            BtnAgregar.Name = "BtnAgregar";
            BtnAgregar.Size = new Size(127, 41);
            BtnAgregar.TabIndex = 21;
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
            BtnEliminar.Location = new Point(440, 17);
            BtnEliminar.Margin = new Padding(2, 3, 2, 3);
            BtnEliminar.Name = "BtnEliminar";
            BtnEliminar.Size = new Size(127, 41);
            BtnEliminar.TabIndex = 20;
            BtnEliminar.Text = " Eliminar";
            BtnEliminar.UseVisualStyleBackColor = false;
            BtnEliminar.Click += BtnEliminar_Click;
            // 
            // BtnExcel
            // 
            BtnExcel.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom1;
            BtnExcel.Cursor = Cursors.Hand;
            BtnExcel.Location = new Point(3, 22);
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
            BtnPDF.Location = new Point(211, 22);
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
            // TlpHorario
            // 
            TlpHorario.AutoSize = true;
            TlpHorario.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            TlpHorario.ColumnCount = 1;
            TlpHorario.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            TlpHorario.Controls.Add(LblHorarioDeClases, 0, 1);
            TlpHorario.Controls.Add(DgvHorario, 0, 2);
            TlpHorario.Dock = DockStyle.Top;
            TlpHorario.Location = new Point(8, 94);
            TlpHorario.Name = "TlpHorario";
            TlpHorario.RowCount = 3;
            TlpHorario.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            TlpHorario.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            TlpHorario.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            TlpHorario.Size = new Size(873, 482);
            TlpHorario.TabIndex = 1;
            // 
            // LblHorarioDeClases
            // 
            LblHorarioDeClases.Anchor = AnchorStyles.Top;
            LblHorarioDeClases.AutoSize = true;
            LblHorarioDeClases.BackColor = Color.Transparent;
            LblHorarioDeClases.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblHorarioDeClases.ForeColor = Color.Black;
            LblHorarioDeClases.Location = new Point(348, 25);
            LblHorarioDeClases.Margin = new Padding(2, 0, 2, 0);
            LblHorarioDeClases.Name = "LblHorarioDeClases";
            LblHorarioDeClases.Size = new Size(177, 28);
            LblHorarioDeClases.TabIndex = 2;
            LblHorarioDeClases.Text = "Horario de Clases";
            LblHorarioDeClases.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // DgvHorario
            // 
            DgvHorario.AllowUserToAddRows = false;
            DgvHorario.AllowUserToDeleteRows = false;
            DgvHorario.BackgroundColor = Color.AliceBlue;
            DgvHorario.BorderStyle = BorderStyle.Fixed3D;
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = Color.FromArgb(1, 0, 138);
            dataGridViewCellStyle9.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle9.ForeColor = Color.White;
            dataGridViewCellStyle9.SelectionBackColor = Color.FromArgb(1, 0, 138);
            dataGridViewCellStyle9.SelectionForeColor = Color.White;
            dataGridViewCellStyle9.WrapMode = DataGridViewTriState.True;
            DgvHorario.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle9;
            DgvHorario.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DgvHorario.Columns.AddRange(new DataGridViewColumn[] { ColHora, ColLunes, ColMartes, ColMiercoles, ColJueves, ColViernes, ColSabado });
            DgvHorario.Dock = DockStyle.Fill;
            DgvHorario.EnableHeadersVisualStyles = false;
            DgvHorario.GridColor = Color.White;
            DgvHorario.Location = new Point(3, 68);
            DgvHorario.MultiSelect = false;
            DgvHorario.Name = "DgvHorario";
            DgvHorario.ReadOnly = true;
            DgvHorario.RowHeadersVisible = false;
            DgvHorario.RowHeadersWidth = 51;
            DgvHorario.ScrollBars = ScrollBars.None;
            DgvHorario.SelectionMode = DataGridViewSelectionMode.CellSelect;
            DgvHorario.Size = new Size(867, 411);
            DgvHorario.TabIndex = 3;
            // 
            // ColHora
            // 
            dataGridViewCellStyle10.BackColor = Color.AliceBlue;
            dataGridViewCellStyle10.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle10.ForeColor = Color.Black;
            dataGridViewCellStyle10.SelectionBackColor = Color.LightGray;
            dataGridViewCellStyle10.SelectionForeColor = Color.Black;
            ColHora.DefaultCellStyle = dataGridViewCellStyle10;
            ColHora.HeaderText = "HORA";
            ColHora.MinimumWidth = 125;
            ColHora.Name = "ColHora";
            ColHora.ReadOnly = true;
            ColHora.Width = 125;
            // 
            // ColLunes
            // 
            ColLunes.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle11.BackColor = Color.AliceBlue;
            dataGridViewCellStyle11.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle11.ForeColor = Color.Black;
            dataGridViewCellStyle11.SelectionBackColor = Color.LightGray;
            dataGridViewCellStyle11.SelectionForeColor = Color.Black;
            ColLunes.DefaultCellStyle = dataGridViewCellStyle11;
            ColLunes.HeaderText = "LUNES";
            ColLunes.MinimumWidth = 125;
            ColLunes.Name = "ColLunes";
            ColLunes.ReadOnly = true;
            // 
            // ColMartes
            // 
            ColMartes.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle12.BackColor = Color.AliceBlue;
            dataGridViewCellStyle12.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle12.ForeColor = Color.Black;
            dataGridViewCellStyle12.SelectionBackColor = Color.LightGray;
            dataGridViewCellStyle12.SelectionForeColor = Color.Black;
            ColMartes.DefaultCellStyle = dataGridViewCellStyle12;
            ColMartes.HeaderText = "MARTES";
            ColMartes.MinimumWidth = 125;
            ColMartes.Name = "ColMartes";
            ColMartes.ReadOnly = true;
            // 
            // ColMiercoles
            // 
            ColMiercoles.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle13.BackColor = Color.AliceBlue;
            dataGridViewCellStyle13.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle13.ForeColor = Color.Black;
            dataGridViewCellStyle13.SelectionBackColor = Color.LightGray;
            dataGridViewCellStyle13.SelectionForeColor = Color.Black;
            ColMiercoles.DefaultCellStyle = dataGridViewCellStyle13;
            ColMiercoles.HeaderText = "MIÉRCOLES";
            ColMiercoles.MinimumWidth = 125;
            ColMiercoles.Name = "ColMiercoles";
            ColMiercoles.ReadOnly = true;
            // 
            // ColJueves
            // 
            ColJueves.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle14.BackColor = Color.AliceBlue;
            dataGridViewCellStyle14.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle14.ForeColor = Color.Black;
            dataGridViewCellStyle14.SelectionBackColor = Color.LightGray;
            dataGridViewCellStyle14.SelectionForeColor = Color.Black;
            ColJueves.DefaultCellStyle = dataGridViewCellStyle14;
            ColJueves.HeaderText = "JUEVES";
            ColJueves.MinimumWidth = 125;
            ColJueves.Name = "ColJueves";
            ColJueves.ReadOnly = true;
            // 
            // ColViernes
            // 
            ColViernes.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle15.BackColor = Color.AliceBlue;
            dataGridViewCellStyle15.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle15.ForeColor = Color.Black;
            dataGridViewCellStyle15.SelectionBackColor = Color.LightGray;
            dataGridViewCellStyle15.SelectionForeColor = Color.Black;
            ColViernes.DefaultCellStyle = dataGridViewCellStyle15;
            ColViernes.HeaderText = "VIERNES";
            ColViernes.MinimumWidth = 125;
            ColViernes.Name = "ColViernes";
            ColViernes.ReadOnly = true;
            // 
            // ColSabado
            // 
            ColSabado.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle16.BackColor = Color.AliceBlue;
            dataGridViewCellStyle16.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle16.ForeColor = Color.Black;
            dataGridViewCellStyle16.SelectionBackColor = Color.LightGray;
            dataGridViewCellStyle16.SelectionForeColor = Color.Black;
            ColSabado.DefaultCellStyle = dataGridViewCellStyle16;
            ColSabado.HeaderText = "SÁBADO";
            ColSabado.MinimumWidth = 125;
            ColSabado.Name = "ColSabado";
            ColSabado.ReadOnly = true;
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
            TlpCampos.Dock = DockStyle.Top;
            TlpCampos.Location = new Point(8, 8);
            TlpCampos.Name = "TlpCampos";
            TlpCampos.RowCount = 2;
            TlpCampos.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            TlpCampos.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            TlpCampos.Size = new Size(873, 86);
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
            // HorarioAsignaturasManual
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            AutoScrollMargin = new Size(15, 15);
            AutoScrollMinSize = new Size(900, 800);
            BackColor = Color.White;
            Controls.Add(TlpPrincipal);
            DoubleBuffered = true;
            Name = "HorarioAsignaturasManual";
            Size = new Size(603, 478);
            Load += HorarioAsignaturasManual_Load;
            TlpPrincipal.ResumeLayout(false);
            TlpPrincipal.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)PnlSuperior).EndInit();
            PnlSuperior.ResumeLayout(false);
            PnlSuperior.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)PicLogo).EndInit();
            PnlContenedor.ResumeLayout(false);
            PnlContenedor.PerformLayout();
            PnlBotones.ResumeLayout(false);
            TlpHorario.ResumeLayout(false);
            TlpHorario.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DgvHorario).EndInit();
            TlpCampos.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel TlpPrincipal;
        private Krypton.Toolkit.KryptonPanel PnlSuperior;
        private Label LblTitulo;
        private Panel PnlContenedor;
        private Label LblAsignatura;
        private ComboBox CmbSemestre;
        private Label LblSemestre;
        private Label LblSeccion;
        private ComboBox CmbAsignatura;
        private ComboBox CmbSeccion;
        private TableLayoutPanel TlpCampos;
        private TableLayoutPanel TlpHorario;
        private Label LblHorarioDeClases;
        private DataGridView DgvHorario;
        private PictureBox PicLogo;
        private Panel PnlBotones;
        private DataGridViewTextBoxColumn ColHora;
        private DataGridViewTextBoxColumn ColLunes;
        private DataGridViewTextBoxColumn ColMartes;
        private DataGridViewTextBoxColumn ColMiercoles;
        private DataGridViewTextBoxColumn ColJueves;
        private DataGridViewTextBoxColumn ColViernes;
        private DataGridViewTextBoxColumn ColSabado;
        private Label LblModoManual;
        private Krypton.Toolkit.KryptonButton BtnExcel;
        private Krypton.Toolkit.KryptonButton BtnPDF;
        private ComboBox CmbHoraInicio; // New
        private Label LblHoraInicio;    // New
        private ComboBox CmbHoraFin;    // New
        private Label LblHoraFin;       // New
        private Button BtnFinalizar;
        private Button BtnAgregar;
        private Button BtnEliminar;
    }
}
