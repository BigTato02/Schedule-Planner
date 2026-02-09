namespace Presentacion.Views
{
    partial class PerfilDelUsuario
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PerfilDelUsuario));
            PnlSuperior = new Krypton.Toolkit.KryptonPanel();
            LblTitulo = new Label();
            TlpImagen = new TableLayoutPanel();
            PicImagen = new PictureBox();
            PicUnefa = new PictureBox();
            PnlTituloDatosPersonales = new Krypton.Toolkit.KryptonPanel();
            LblTituloDatosPersonales = new Label();
            TlpDatosPersonales = new TableLayoutPanel();
            PnlContenedorDeCampos = new Krypton.Toolkit.KryptonPanel();
            TlpDatos2 = new TableLayoutPanel();
            TxtEmail = new Krypton.Toolkit.KryptonTextBox();
            TxtCargo = new Krypton.Toolkit.KryptonTextBox();
            TxtCedula = new Krypton.Toolkit.KryptonTextBox();
            TxtGenero = new Krypton.Toolkit.KryptonTextBox();
            LblCedula = new Label();
            LblEmail = new Label();
            LblCargo = new Label();
            LblGenero = new Label();
            TlpDatos1 = new TableLayoutPanel();
            TxtUsuario = new Krypton.Toolkit.KryptonTextBox();
            TxtTelefono = new Krypton.Toolkit.KryptonTextBox();
            TxtApellido = new Krypton.Toolkit.KryptonTextBox();
            LblNombre = new Label();
            LblApellido = new Label();
            LblTelefono = new Label();
            label2 = new Label();
            TxtNombre = new Krypton.Toolkit.KryptonTextBox();
            PnlEspacioAbajo = new Panel();
            ((System.ComponentModel.ISupportInitialize)PnlSuperior).BeginInit();
            PnlSuperior.SuspendLayout();
            TlpImagen.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)PicImagen).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PicUnefa).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PnlTituloDatosPersonales).BeginInit();
            PnlTituloDatosPersonales.SuspendLayout();
            TlpDatosPersonales.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)PnlContenedorDeCampos).BeginInit();
            PnlContenedorDeCampos.SuspendLayout();
            TlpDatos2.SuspendLayout();
            TlpDatos1.SuspendLayout();
            SuspendLayout();
            // 
            // PnlSuperior
            // 
            PnlSuperior.Controls.Add(LblTitulo);
            PnlSuperior.Dock = DockStyle.Top;
            PnlSuperior.Location = new Point(10, 10);
            PnlSuperior.Name = "PnlSuperior";
            PnlSuperior.Size = new Size(342, 71);
            PnlSuperior.StateCommon.Color1 = Color.FromArgb(1, 0, 138);
            PnlSuperior.StateCommon.Color2 = Color.Blue;
            PnlSuperior.StateCommon.ColorAngle = -100F;
            PnlSuperior.StateCommon.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Dashed;
            PnlSuperior.TabIndex = 1;
            // 
            // LblTitulo
            // 
            LblTitulo.Anchor = AnchorStyles.Left;
            LblTitulo.BackColor = Color.Transparent;
            LblTitulo.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblTitulo.ForeColor = Color.White;
            LblTitulo.Location = new Point(15, 14);
            LblTitulo.Name = "LblTitulo";
            LblTitulo.Size = new Size(296, 41);
            LblTitulo.TabIndex = 1;
            LblTitulo.Text = "Planificador de Horarios";
            LblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // TlpImagen
            // 
            TlpImagen.ColumnCount = 2;
            TlpImagen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            TlpImagen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            TlpImagen.Controls.Add(PicImagen, 0, 0);
            TlpImagen.Controls.Add(PicUnefa, 1, 0);
            TlpImagen.Dock = DockStyle.Top;
            TlpImagen.Location = new Point(10, 81);
            TlpImagen.Name = "TlpImagen";
            TlpImagen.RowCount = 1;
            TlpImagen.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            TlpImagen.Size = new Size(342, 250);
            TlpImagen.TabIndex = 2;
            // 
            // PicImagen
            // 
            PicImagen.Dock = DockStyle.Fill;
            PicImagen.Image = (Image)resources.GetObject("PicImagen.Image");
            PicImagen.Location = new Point(3, 3);
            PicImagen.Name = "PicImagen";
            PicImagen.Size = new Size(165, 244);
            PicImagen.SizeMode = PictureBoxSizeMode.Zoom;
            PicImagen.TabIndex = 0;
            PicImagen.TabStop = false;
            // 
            // PicUnefa
            // 
            PicUnefa.Dock = DockStyle.Fill;
            PicUnefa.Image = (Image)resources.GetObject("PicUnefa.Image");
            PicUnefa.Location = new Point(174, 3);
            PicUnefa.Name = "PicUnefa";
            PicUnefa.Size = new Size(165, 244);
            PicUnefa.SizeMode = PictureBoxSizeMode.StretchImage;
            PicUnefa.TabIndex = 1;
            PicUnefa.TabStop = false;
            // 
            // PnlTituloDatosPersonales
            // 
            PnlTituloDatosPersonales.Controls.Add(LblTituloDatosPersonales);
            PnlTituloDatosPersonales.Dock = DockStyle.Top;
            PnlTituloDatosPersonales.Location = new Point(10, 331);
            PnlTituloDatosPersonales.Name = "PnlTituloDatosPersonales";
            PnlTituloDatosPersonales.Size = new Size(342, 71);
            PnlTituloDatosPersonales.StateCommon.Color1 = Color.FromArgb(1, 0, 138);
            PnlTituloDatosPersonales.StateCommon.Color2 = Color.Blue;
            PnlTituloDatosPersonales.StateCommon.ColorAngle = -100F;
            PnlTituloDatosPersonales.StateCommon.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Dashed;
            PnlTituloDatosPersonales.TabIndex = 4;
            // 
            // LblTituloDatosPersonales
            // 
            LblTituloDatosPersonales.Anchor = AnchorStyles.Left;
            LblTituloDatosPersonales.BackColor = Color.Transparent;
            LblTituloDatosPersonales.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblTituloDatosPersonales.ForeColor = Color.White;
            LblTituloDatosPersonales.Location = new Point(15, 16);
            LblTituloDatosPersonales.Name = "LblTituloDatosPersonales";
            LblTituloDatosPersonales.Size = new Size(226, 41);
            LblTituloDatosPersonales.TabIndex = 1;
            LblTituloDatosPersonales.Text = "Datos Personales";
            LblTituloDatosPersonales.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // TlpDatosPersonales
            // 
            TlpDatosPersonales.AutoSize = true;
            TlpDatosPersonales.ColumnCount = 1;
            TlpDatosPersonales.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            TlpDatosPersonales.Controls.Add(PnlContenedorDeCampos, 0, 0);
            TlpDatosPersonales.Dock = DockStyle.Top;
            TlpDatosPersonales.Location = new Point(10, 402);
            TlpDatosPersonales.Name = "TlpDatosPersonales";
            TlpDatosPersonales.RowCount = 1;
            TlpDatosPersonales.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            TlpDatosPersonales.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            TlpDatosPersonales.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            TlpDatosPersonales.Size = new Size(342, 364);
            TlpDatosPersonales.TabIndex = 0;
            // 
            // PnlContenedorDeCampos
            // 
            PnlContenedorDeCampos.Controls.Add(TlpDatos2);
            PnlContenedorDeCampos.Controls.Add(TlpDatos1);
            PnlContenedorDeCampos.Dock = DockStyle.Fill;
            PnlContenedorDeCampos.Location = new Point(3, 3);
            PnlContenedorDeCampos.Name = "PnlContenedorDeCampos";
            PnlContenedorDeCampos.Padding = new Padding(10);
            PnlContenedorDeCampos.Size = new Size(336, 358);
            PnlContenedorDeCampos.StateCommon.Color1 = Color.White;
            PnlContenedorDeCampos.StateCommon.Color2 = Color.White;
            PnlContenedorDeCampos.TabIndex = 0;
            // 
            // TlpDatos2
            // 
            TlpDatos2.ColumnCount = 2;
            TlpDatos2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            TlpDatos2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            TlpDatos2.Controls.Add(TxtEmail, 1, 3);
            TlpDatos2.Controls.Add(TxtCargo, 1, 2);
            TlpDatos2.Controls.Add(TxtCedula, 1, 1);
            TlpDatos2.Controls.Add(TxtGenero, 1, 0);
            TlpDatos2.Controls.Add(LblCedula, 0, 1);
            TlpDatos2.Controls.Add(LblEmail, 0, 3);
            TlpDatos2.Controls.Add(LblCargo, 0, 2);
            TlpDatos2.Controls.Add(LblGenero, 0, 0);
            TlpDatos2.Dock = DockStyle.Top;
            TlpDatos2.Location = new Point(10, 189);
            TlpDatos2.Name = "TlpDatos2";
            TlpDatos2.RowCount = 4;
            TlpDatos2.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            TlpDatos2.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            TlpDatos2.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            TlpDatos2.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            TlpDatos2.Size = new Size(316, 172);
            TlpDatos2.TabIndex = 1;
            // 
            // TxtEmail
            // 
            TxtEmail.Dock = DockStyle.Fill;
            TxtEmail.Enabled = false;
            TxtEmail.Location = new Point(161, 132);
            TxtEmail.Name = "TxtEmail";
            TxtEmail.ReadOnly = true;
            TxtEmail.Size = new Size(152, 27);
            TxtEmail.StateCommon.Back.Color1 = Color.White;
            TxtEmail.StateCommon.Content.Color1 = Color.FromArgb(1, 0, 138);
            TxtEmail.StateCommon.Content.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            TxtEmail.TabIndex = 12;
            TxtEmail.TabStop = false;
            // 
            // TxtCargo
            // 
            TxtCargo.Dock = DockStyle.Fill;
            TxtCargo.Enabled = false;
            TxtCargo.Location = new Point(161, 89);
            TxtCargo.Name = "TxtCargo";
            TxtCargo.ReadOnly = true;
            TxtCargo.Size = new Size(152, 27);
            TxtCargo.StateCommon.Back.Color1 = Color.White;
            TxtCargo.StateCommon.Content.Color1 = Color.FromArgb(1, 0, 138);
            TxtCargo.StateCommon.Content.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            TxtCargo.TabIndex = 11;
            TxtCargo.TabStop = false;
            // 
            // TxtCedula
            // 
            TxtCedula.Dock = DockStyle.Fill;
            TxtCedula.Enabled = false;
            TxtCedula.Location = new Point(161, 46);
            TxtCedula.Name = "TxtCedula";
            TxtCedula.ReadOnly = true;
            TxtCedula.Size = new Size(152, 27);
            TxtCedula.StateCommon.Back.Color1 = Color.White;
            TxtCedula.StateCommon.Content.Color1 = Color.FromArgb(1, 0, 138);
            TxtCedula.StateCommon.Content.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            TxtCedula.TabIndex = 10;
            TxtCedula.TabStop = false;
            // 
            // TxtGenero
            // 
            TxtGenero.Dock = DockStyle.Fill;
            TxtGenero.Enabled = false;
            TxtGenero.Location = new Point(161, 3);
            TxtGenero.Name = "TxtGenero";
            TxtGenero.ReadOnly = true;
            TxtGenero.Size = new Size(152, 27);
            TxtGenero.StateCommon.Back.Color1 = Color.White;
            TxtGenero.StateCommon.Content.Color1 = Color.FromArgb(1, 0, 138);
            TxtGenero.StateCommon.Content.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            TxtGenero.TabIndex = 9;
            TxtGenero.TabStop = false;
            // 
            // LblCedula
            // 
            LblCedula.Anchor = AnchorStyles.Right;
            LblCedula.AutoSize = true;
            LblCedula.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblCedula.ForeColor = Color.Black;
            LblCedula.Location = new Point(95, 54);
            LblCedula.Name = "LblCedula";
            LblCedula.Size = new Size(60, 20);
            LblCedula.TabIndex = 6;
            LblCedula.Text = "Cédula:";
            // 
            // LblEmail
            // 
            LblEmail.Anchor = AnchorStyles.Right;
            LblEmail.AutoSize = true;
            LblEmail.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblEmail.ForeColor = Color.Black;
            LblEmail.Location = new Point(104, 140);
            LblEmail.Name = "LblEmail";
            LblEmail.Size = new Size(51, 20);
            LblEmail.TabIndex = 8;
            LblEmail.Text = "Email:";
            // 
            // LblCargo
            // 
            LblCargo.Anchor = AnchorStyles.Right;
            LblCargo.AutoSize = true;
            LblCargo.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblCargo.ForeColor = Color.Black;
            LblCargo.Location = new Point(101, 97);
            LblCargo.Name = "LblCargo";
            LblCargo.Size = new Size(54, 20);
            LblCargo.TabIndex = 3;
            LblCargo.Text = "Cargo:";
            // 
            // LblGenero
            // 
            LblGenero.Anchor = AnchorStyles.Right;
            LblGenero.AutoSize = true;
            LblGenero.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblGenero.ForeColor = Color.Black;
            LblGenero.Location = new Point(91, 11);
            LblGenero.Name = "LblGenero";
            LblGenero.Size = new Size(64, 20);
            LblGenero.TabIndex = 7;
            LblGenero.Text = "Género:";
            // 
            // TlpDatos1
            // 
            TlpDatos1.ColumnCount = 2;
            TlpDatos1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            TlpDatos1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            TlpDatos1.Controls.Add(TxtUsuario, 1, 3);
            TlpDatos1.Controls.Add(TxtTelefono, 1, 2);
            TlpDatos1.Controls.Add(TxtApellido, 1, 1);
            TlpDatos1.Controls.Add(LblNombre, 0, 0);
            TlpDatos1.Controls.Add(LblApellido, 0, 1);
            TlpDatos1.Controls.Add(LblTelefono, 0, 2);
            TlpDatos1.Controls.Add(label2, 0, 3);
            TlpDatos1.Controls.Add(TxtNombre, 1, 0);
            TlpDatos1.Dock = DockStyle.Top;
            TlpDatos1.Location = new Point(10, 10);
            TlpDatos1.Name = "TlpDatos1";
            TlpDatos1.RowCount = 4;
            TlpDatos1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            TlpDatos1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            TlpDatos1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            TlpDatos1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            TlpDatos1.Size = new Size(316, 179);
            TlpDatos1.TabIndex = 0;
            // 
            // TxtUsuario
            // 
            TxtUsuario.Dock = DockStyle.Fill;
            TxtUsuario.Enabled = false;
            TxtUsuario.Location = new Point(161, 135);
            TxtUsuario.Name = "TxtUsuario";
            TxtUsuario.ReadOnly = true;
            TxtUsuario.Size = new Size(152, 27);
            TxtUsuario.StateCommon.Back.Color1 = Color.White;
            TxtUsuario.StateCommon.Content.Color1 = Color.FromArgb(1, 0, 138);
            TxtUsuario.StateCommon.Content.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            TxtUsuario.TabIndex = 9;
            TxtUsuario.TabStop = false;
            // 
            // TxtTelefono
            // 
            TxtTelefono.Dock = DockStyle.Fill;
            TxtTelefono.Enabled = false;
            TxtTelefono.Location = new Point(161, 91);
            TxtTelefono.Name = "TxtTelefono";
            TxtTelefono.ReadOnly = true;
            TxtTelefono.Size = new Size(152, 27);
            TxtTelefono.StateCommon.Back.Color1 = Color.White;
            TxtTelefono.StateCommon.Content.Color1 = Color.FromArgb(1, 0, 138);
            TxtTelefono.StateCommon.Content.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            TxtTelefono.TabIndex = 8;
            TxtTelefono.TabStop = false;
            // 
            // TxtApellido
            // 
            TxtApellido.Dock = DockStyle.Fill;
            TxtApellido.Enabled = false;
            TxtApellido.Location = new Point(161, 47);
            TxtApellido.Name = "TxtApellido";
            TxtApellido.ReadOnly = true;
            TxtApellido.Size = new Size(152, 27);
            TxtApellido.StateCommon.Back.Color1 = Color.White;
            TxtApellido.StateCommon.Content.Color1 = Color.FromArgb(1, 0, 138);
            TxtApellido.StateCommon.Content.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            TxtApellido.TabIndex = 7;
            TxtApellido.TabStop = false;
            // 
            // LblNombre
            // 
            LblNombre.Anchor = AnchorStyles.Right;
            LblNombre.AutoSize = true;
            LblNombre.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblNombre.ForeColor = Color.Black;
            LblNombre.Location = new Point(77, 12);
            LblNombre.Name = "LblNombre";
            LblNombre.Size = new Size(78, 20);
            LblNombre.TabIndex = 0;
            LblNombre.Text = "Nombres:";
            // 
            // LblApellido
            // 
            LblApellido.Anchor = AnchorStyles.Right;
            LblApellido.AutoSize = true;
            LblApellido.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblApellido.ForeColor = Color.Black;
            LblApellido.Location = new Point(77, 56);
            LblApellido.Name = "LblApellido";
            LblApellido.Size = new Size(78, 20);
            LblApellido.TabIndex = 1;
            LblApellido.Text = "Apellidos:";
            // 
            // LblTelefono
            // 
            LblTelefono.Anchor = AnchorStyles.Right;
            LblTelefono.AutoSize = true;
            LblTelefono.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblTelefono.ForeColor = Color.Black;
            LblTelefono.Location = new Point(81, 100);
            LblTelefono.Name = "LblTelefono";
            LblTelefono.Size = new Size(74, 20);
            LblTelefono.TabIndex = 5;
            LblTelefono.Text = "Teléfono:";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(88, 145);
            label2.Name = "label2";
            label2.Size = new Size(67, 20);
            label2.TabIndex = 2;
            label2.Text = "Usuario:";
            // 
            // TxtNombre
            // 
            TxtNombre.Dock = DockStyle.Fill;
            TxtNombre.Enabled = false;
            TxtNombre.Location = new Point(161, 3);
            TxtNombre.Name = "TxtNombre";
            TxtNombre.ReadOnly = true;
            TxtNombre.Size = new Size(152, 27);
            TxtNombre.StateCommon.Back.Color1 = Color.White;
            TxtNombre.StateCommon.Content.Color1 = Color.FromArgb(1, 0, 138);
            TxtNombre.StateCommon.Content.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            TxtNombre.TabIndex = 6;
            TxtNombre.TabStop = false;
            // 
            // PnlEspacioAbajo
            // 
            PnlEspacioAbajo.AutoSize = true;
            PnlEspacioAbajo.Dock = DockStyle.Top;
            PnlEspacioAbajo.Location = new Point(10, 766);
            PnlEspacioAbajo.Name = "PnlEspacioAbajo";
            PnlEspacioAbajo.Size = new Size(342, 0);
            PnlEspacioAbajo.TabIndex = 6;
            // 
            // PerfilDelUsuario
            // 
            AutoScaleMode = AutoScaleMode.None;
            AutoScroll = true;
            BackColor = Color.White;
            BackgroundImageLayout = ImageLayout.Stretch;
            Controls.Add(PnlEspacioAbajo);
            Controls.Add(TlpDatosPersonales);
            Controls.Add(PnlTituloDatosPersonales);
            Controls.Add(TlpImagen);
            Controls.Add(PnlSuperior);
            DoubleBuffered = true;
            Name = "PerfilDelUsuario";
            Padding = new Padding(10);
            Size = new Size(362, 783);
            Load += PerfilDelUsuario_Load;
            Resize += PerfilDelUsuario_Resize;
            ((System.ComponentModel.ISupportInitialize)PnlSuperior).EndInit();
            PnlSuperior.ResumeLayout(false);
            TlpImagen.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)PicImagen).EndInit();
            ((System.ComponentModel.ISupportInitialize)PicUnefa).EndInit();
            ((System.ComponentModel.ISupportInitialize)PnlTituloDatosPersonales).EndInit();
            PnlTituloDatosPersonales.ResumeLayout(false);
            TlpDatosPersonales.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)PnlContenedorDeCampos).EndInit();
            PnlContenedorDeCampos.ResumeLayout(false);
            TlpDatos2.ResumeLayout(false);
            TlpDatos2.PerformLayout();
            TlpDatos1.ResumeLayout(false);
            TlpDatos1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Krypton.Toolkit.KryptonPanel PnlSuperior;
        private Label LblTitulo;
        private TableLayoutPanel TlpImagen;
        private PictureBox PicImagen;
        private Krypton.Toolkit.KryptonPanel PnlTituloDatosPersonales;
        private Label LblTituloDatosPersonales;
        private TableLayoutPanel TlpDatosPersonales;
        private Krypton.Toolkit.KryptonPanel PnlContenedorDeCampos;
        private PictureBox PicUnefa;
        private TableLayoutPanel TlpDatos1;
        private Label LblNombre;
        private TableLayoutPanel TlpDatos2;
        private Label LblCargo;
        private Label label2;
        private Label LblApellido;
        private Label LblTelefono;
        private Label LblCedula;
        private Label LblGenero;
        private Label LblEmail;
        private Panel PnlEspacioAbajo;
        private Krypton.Toolkit.KryptonTextBox TxtNombre;
        private Krypton.Toolkit.KryptonTextBox TxtEmail;
        private Krypton.Toolkit.KryptonTextBox TxtCargo;
        private Krypton.Toolkit.KryptonTextBox TxtCedula;
        private Krypton.Toolkit.KryptonTextBox TxtGenero;
        private Krypton.Toolkit.KryptonTextBox TxtUsuario;
        private Krypton.Toolkit.KryptonTextBox TxtTelefono;
        private Krypton.Toolkit.KryptonTextBox TxtApellido;
    }
}
