namespace Presentacion.Views
{
    partial class AcercaDe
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AcercaDe));
            PnlSuperior = new Krypton.Toolkit.KryptonPanel();
            PicLogo = new PictureBox();
            LblSubtitulo = new Label();
            LblTitulo = new Label();
            TlpDescripcion = new TableLayoutPanel();
            LblDescripcion = new Label();
            LblTegnologiasUtilizadas = new Label();
            PnlTecnologiasUtilizadas = new Panel();
            TlpTecnologias = new TableLayoutPanel();
            PicSqlServer = new PictureBox();
            PicPuntoNet = new PictureBox();
            PicCsharp = new PictureBox();
            PicVisualStudio = new PictureBox();
            TlpInformacion1 = new TableLayoutPanel();
            LblArquitecto = new Label();
            LblWilmerApolinar = new Label();
            TlpInformacion2 = new TableLayoutPanel();
            LblLiderLogica = new Label();
            LblLiderUI = new Label();
            LblLideres = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            LblDesarrolladorLogica = new Label();
            LblDesarrolladorUI = new Label();
            LblDesarrolladores = new Label();
            tableLayoutPanel2 = new TableLayoutPanel();
            LblTelefonos = new Label();
            LblSoporteTecnico = new Label();
            ((System.ComponentModel.ISupportInitialize)PnlSuperior).BeginInit();
            PnlSuperior.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)PicLogo).BeginInit();
            TlpDescripcion.SuspendLayout();
            PnlTecnologiasUtilizadas.SuspendLayout();
            TlpTecnologias.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)PicSqlServer).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PicPuntoNet).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PicCsharp).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PicVisualStudio).BeginInit();
            TlpInformacion1.SuspendLayout();
            TlpInformacion2.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            SuspendLayout();
            // 
            // PnlSuperior
            // 
            PnlSuperior.Controls.Add(PicLogo);
            PnlSuperior.Controls.Add(LblSubtitulo);
            PnlSuperior.Controls.Add(LblTitulo);
            PnlSuperior.Dock = DockStyle.Top;
            PnlSuperior.Location = new Point(10, 10);
            PnlSuperior.Margin = new Padding(2);
            PnlSuperior.Name = "PnlSuperior";
            PnlSuperior.Size = new Size(432, 81);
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
            PicLogo.Location = new Point(30, 2);
            PicLogo.Name = "PicLogo";
            PicLogo.Size = new Size(82, 77);
            PicLogo.SizeMode = PictureBoxSizeMode.CenterImage;
            PicLogo.TabIndex = 4;
            PicLogo.TabStop = false;
            // 
            // LblSubtitulo
            // 
            LblSubtitulo.AutoSize = true;
            LblSubtitulo.BackColor = Color.Transparent;
            LblSubtitulo.Font = new Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LblSubtitulo.ForeColor = Color.White;
            LblSubtitulo.Location = new Point(131, 47);
            LblSubtitulo.Name = "LblSubtitulo";
            LblSubtitulo.Size = new Size(237, 17);
            LblSubtitulo.TabIndex = 3;
            LblSubtitulo.Text = "Sistema de Creación de Horarios - v3.8";
            // 
            // LblTitulo
            // 
            LblTitulo.AutoSize = true;
            LblTitulo.BackColor = Color.Transparent;
            LblTitulo.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblTitulo.ForeColor = Color.White;
            LblTitulo.Location = new Point(116, 13);
            LblTitulo.Margin = new Padding(2, 0, 2, 0);
            LblTitulo.Name = "LblTitulo";
            LblTitulo.Size = new Size(275, 31);
            LblTitulo.TabIndex = 1;
            LblTitulo.Text = "Planificador de Horarios";
            // 
            // TlpDescripcion
            // 
            TlpDescripcion.BackColor = Color.FromArgb(19, 19, 19);
            TlpDescripcion.ColumnCount = 1;
            TlpDescripcion.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            TlpDescripcion.Controls.Add(LblDescripcion, 0, 1);
            TlpDescripcion.Controls.Add(LblTegnologiasUtilizadas, 0, 3);
            TlpDescripcion.Controls.Add(PnlTecnologiasUtilizadas, 0, 4);
            TlpDescripcion.Dock = DockStyle.Top;
            TlpDescripcion.Location = new Point(10, 91);
            TlpDescripcion.Name = "TlpDescripcion";
            TlpDescripcion.RowCount = 5;
            TlpDescripcion.RowStyles.Add(new RowStyle(SizeType.Absolute, 15F));
            TlpDescripcion.RowStyles.Add(new RowStyle(SizeType.Percent, 35.43046F));
            TlpDescripcion.RowStyles.Add(new RowStyle(SizeType.Percent, 3.642384F));
            TlpDescripcion.RowStyles.Add(new RowStyle(SizeType.Percent, 10.5960264F));
            TlpDescripcion.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            TlpDescripcion.Size = new Size(432, 317);
            TlpDescripcion.TabIndex = 3;
            // 
            // LblDescripcion
            // 
            LblDescripcion.AutoSize = true;
            LblDescripcion.Dock = DockStyle.Fill;
            LblDescripcion.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LblDescripcion.ForeColor = Color.White;
            LblDescripcion.Location = new Point(3, 15);
            LblDescripcion.Name = "LblDescripcion";
            LblDescripcion.Size = new Size(426, 107);
            LblDescripcion.TabIndex = 0;
            LblDescripcion.Text = resources.GetString("LblDescripcion.Text");
            LblDescripcion.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // LblTegnologiasUtilizadas
            // 
            LblTegnologiasUtilizadas.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            LblTegnologiasUtilizadas.AutoSize = true;
            LblTegnologiasUtilizadas.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblTegnologiasUtilizadas.ForeColor = Color.Blue;
            LblTegnologiasUtilizadas.Location = new Point(3, 134);
            LblTegnologiasUtilizadas.Name = "LblTegnologiasUtilizadas";
            LblTegnologiasUtilizadas.Size = new Size(276, 31);
            LblTegnologiasUtilizadas.TabIndex = 1;
            LblTegnologiasUtilizadas.Text = "    Tecnologías Utilizadas\r\n";
            // 
            // PnlTecnologiasUtilizadas
            // 
            PnlTecnologiasUtilizadas.AutoScroll = true;
            PnlTecnologiasUtilizadas.Controls.Add(TlpTecnologias);
            PnlTecnologiasUtilizadas.Dock = DockStyle.Fill;
            PnlTecnologiasUtilizadas.ForeColor = Color.FromArgb(19, 19, 19);
            PnlTecnologiasUtilizadas.Location = new Point(3, 168);
            PnlTecnologiasUtilizadas.Name = "PnlTecnologiasUtilizadas";
            PnlTecnologiasUtilizadas.Padding = new Padding(15);
            PnlTecnologiasUtilizadas.Size = new Size(426, 146);
            PnlTecnologiasUtilizadas.TabIndex = 2;
            // 
            // TlpTecnologias
            // 
            TlpTecnologias.BackColor = Color.FromArgb(19, 19, 19);
            TlpTecnologias.ColumnCount = 4;
            TlpTecnologias.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            TlpTecnologias.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            TlpTecnologias.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            TlpTecnologias.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            TlpTecnologias.Controls.Add(PicSqlServer, 3, 0);
            TlpTecnologias.Controls.Add(PicPuntoNet, 2, 0);
            TlpTecnologias.Controls.Add(PicCsharp, 0, 0);
            TlpTecnologias.Controls.Add(PicVisualStudio, 1, 0);
            TlpTecnologias.Dock = DockStyle.Fill;
            TlpTecnologias.Location = new Point(15, 15);
            TlpTecnologias.Name = "TlpTecnologias";
            TlpTecnologias.RowCount = 1;
            TlpTecnologias.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            TlpTecnologias.Size = new Size(396, 116);
            TlpTecnologias.TabIndex = 8;
            // 
            // PicSqlServer
            // 
            PicSqlServer.BackColor = Color.Transparent;
            PicSqlServer.BorderStyle = BorderStyle.FixedSingle;
            PicSqlServer.Dock = DockStyle.Top;
            PicSqlServer.Image = (Image)resources.GetObject("PicSqlServer.Image");
            PicSqlServer.Location = new Point(300, 3);
            PicSqlServer.Name = "PicSqlServer";
            PicSqlServer.Size = new Size(93, 110);
            PicSqlServer.SizeMode = PictureBoxSizeMode.Zoom;
            PicSqlServer.TabIndex = 7;
            PicSqlServer.TabStop = false;
            // 
            // PicPuntoNet
            // 
            PicPuntoNet.BackColor = Color.Transparent;
            PicPuntoNet.BorderStyle = BorderStyle.FixedSingle;
            PicPuntoNet.Dock = DockStyle.Top;
            PicPuntoNet.Image = Properties.Resources._net;
            PicPuntoNet.Location = new Point(201, 3);
            PicPuntoNet.Name = "PicPuntoNet";
            PicPuntoNet.Size = new Size(93, 110);
            PicPuntoNet.SizeMode = PictureBoxSizeMode.Zoom;
            PicPuntoNet.TabIndex = 6;
            PicPuntoNet.TabStop = false;
            // 
            // PicCsharp
            // 
            PicCsharp.BackColor = Color.Transparent;
            PicCsharp.BorderStyle = BorderStyle.FixedSingle;
            PicCsharp.Dock = DockStyle.Top;
            PicCsharp.Image = Properties.Resources.Csharp_Logo;
            PicCsharp.Location = new Point(3, 3);
            PicCsharp.Name = "PicCsharp";
            PicCsharp.Size = new Size(93, 110);
            PicCsharp.SizeMode = PictureBoxSizeMode.Zoom;
            PicCsharp.TabIndex = 4;
            PicCsharp.TabStop = false;
            // 
            // PicVisualStudio
            // 
            PicVisualStudio.BackColor = Color.Transparent;
            PicVisualStudio.BorderStyle = BorderStyle.FixedSingle;
            PicVisualStudio.Dock = DockStyle.Top;
            PicVisualStudio.Image = Properties.Resources.VS2026;
            PicVisualStudio.Location = new Point(102, 3);
            PicVisualStudio.Name = "PicVisualStudio";
            PicVisualStudio.Size = new Size(93, 110);
            PicVisualStudio.SizeMode = PictureBoxSizeMode.Zoom;
            PicVisualStudio.TabIndex = 5;
            PicVisualStudio.TabStop = false;
            // 
            // TlpInformacion1
            // 
            TlpInformacion1.ColumnCount = 1;
            TlpInformacion1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            TlpInformacion1.Controls.Add(LblArquitecto, 0, 0);
            TlpInformacion1.Controls.Add(LblWilmerApolinar, 0, 1);
            TlpInformacion1.Dock = DockStyle.Top;
            TlpInformacion1.Location = new Point(10, 408);
            TlpInformacion1.Name = "TlpInformacion1";
            TlpInformacion1.RowCount = 2;
            TlpInformacion1.RowStyles.Add(new RowStyle(SizeType.Absolute, 33F));
            TlpInformacion1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            TlpInformacion1.Size = new Size(432, 66);
            TlpInformacion1.TabIndex = 4;
            // 
            // LblArquitecto
            // 
            LblArquitecto.AutoSize = true;
            LblArquitecto.Dock = DockStyle.Left;
            LblArquitecto.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblArquitecto.ForeColor = Color.Blue;
            LblArquitecto.Location = new Point(3, 0);
            LblArquitecto.Name = "LblArquitecto";
            LblArquitecto.Size = new Size(215, 33);
            LblArquitecto.TabIndex = 5;
            LblArquitecto.Text = "Arquitecto del Software";
            // 
            // LblWilmerApolinar
            // 
            LblWilmerApolinar.AutoSize = true;
            LblWilmerApolinar.BackColor = Color.Transparent;
            LblWilmerApolinar.Dock = DockStyle.Left;
            LblWilmerApolinar.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LblWilmerApolinar.ForeColor = Color.White;
            LblWilmerApolinar.Location = new Point(3, 33);
            LblWilmerApolinar.Name = "LblWilmerApolinar";
            LblWilmerApolinar.Size = new Size(277, 33);
            LblWilmerApolinar.TabIndex = 4;
            LblWilmerApolinar.Text = "• Ingeniero en Sistemas Wilmer Apolinar";
            // 
            // TlpInformacion2
            // 
            TlpInformacion2.ColumnCount = 1;
            TlpInformacion2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            TlpInformacion2.Controls.Add(LblLiderLogica, 0, 2);
            TlpInformacion2.Controls.Add(LblLiderUI, 0, 1);
            TlpInformacion2.Controls.Add(LblLideres, 0, 0);
            TlpInformacion2.Dock = DockStyle.Top;
            TlpInformacion2.Location = new Point(10, 474);
            TlpInformacion2.Name = "TlpInformacion2";
            TlpInformacion2.RowCount = 3;
            TlpInformacion2.RowStyles.Add(new RowStyle(SizeType.Absolute, 31F));
            TlpInformacion2.RowStyles.Add(new RowStyle(SizeType.Percent, 56.81818F));
            TlpInformacion2.RowStyles.Add(new RowStyle(SizeType.Percent, 43.18182F));
            TlpInformacion2.Size = new Size(432, 93);
            TlpInformacion2.TabIndex = 5;
            // 
            // LblLiderLogica
            // 
            LblLiderLogica.AutoSize = true;
            LblLiderLogica.BackColor = Color.Transparent;
            LblLiderLogica.Dock = DockStyle.Left;
            LblLiderLogica.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LblLiderLogica.ForeColor = Color.White;
            LblLiderLogica.Location = new Point(3, 66);
            LblLiderLogica.Name = "LblLiderLogica";
            LblLiderLogica.Size = new Size(309, 27);
            LblLiderLogica.TabIndex = 5;
            LblLiderLogica.Text = "• Mauro Castillo (Lógica de Negocio y Datos)";
            // 
            // LblLiderUI
            // 
            LblLiderUI.AutoSize = true;
            LblLiderUI.BackColor = Color.Transparent;
            LblLiderUI.Dock = DockStyle.Left;
            LblLiderUI.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LblLiderUI.ForeColor = Color.White;
            LblLiderUI.Location = new Point(3, 31);
            LblLiderUI.Name = "LblLiderUI";
            LblLiderUI.Size = new Size(182, 35);
            LblLiderUI.TabIndex = 4;
            LblLiderUI.Text = "• María Rodríguez (UI/UX)\r\n";
            // 
            // LblLideres
            // 
            LblLideres.AutoSize = true;
            LblLideres.Dock = DockStyle.Left;
            LblLideres.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblLideres.ForeColor = Color.Blue;
            LblLideres.Location = new Point(3, 0);
            LblLideres.Name = "LblLideres";
            LblLideres.Size = new Size(149, 31);
            LblLideres.TabIndex = 2;
            LblLideres.Text = "Líderes Técnicos";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(LblDesarrolladorLogica, 0, 2);
            tableLayoutPanel1.Controls.Add(LblDesarrolladorUI, 0, 1);
            tableLayoutPanel1.Controls.Add(LblDesarrolladores, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Top;
            tableLayoutPanel1.Location = new Point(10, 567);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 31F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 56.81818F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 43.18182F));
            tableLayoutPanel1.Size = new Size(432, 92);
            tableLayoutPanel1.TabIndex = 6;
            // 
            // LblDesarrolladorLogica
            // 
            LblDesarrolladorLogica.AutoSize = true;
            LblDesarrolladorLogica.BackColor = Color.Transparent;
            LblDesarrolladorLogica.Dock = DockStyle.Left;
            LblDesarrolladorLogica.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LblDesarrolladorLogica.ForeColor = Color.White;
            LblDesarrolladorLogica.Location = new Point(3, 65);
            LblDesarrolladorLogica.Name = "LblDesarrolladorLogica";
            LblDesarrolladorLogica.Size = new Size(304, 27);
            LblDesarrolladorLogica.TabIndex = 5;
            LblDesarrolladorLogica.Text = "• José Adarmes (Lógica de Negocio y Datos)";
            // 
            // LblDesarrolladorUI
            // 
            LblDesarrolladorUI.AutoSize = true;
            LblDesarrolladorUI.BackColor = Color.Transparent;
            LblDesarrolladorUI.Dock = DockStyle.Left;
            LblDesarrolladorUI.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LblDesarrolladorUI.ForeColor = Color.White;
            LblDesarrolladorUI.Location = new Point(3, 31);
            LblDesarrolladorUI.Name = "LblDesarrolladorUI";
            LblDesarrolladorUI.Size = new Size(165, 34);
            LblDesarrolladorUI.TabIndex = 4;
            LblDesarrolladorUI.Text = "• Iliane Romero (UI/UX)\r\n";
            // 
            // LblDesarrolladores
            // 
            LblDesarrolladores.AutoSize = true;
            LblDesarrolladores.Dock = DockStyle.Left;
            LblDesarrolladores.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblDesarrolladores.ForeColor = Color.Blue;
            LblDesarrolladores.Location = new Point(3, 0);
            LblDesarrolladores.Name = "LblDesarrolladores";
            LblDesarrolladores.Size = new Size(145, 31);
            LblDesarrolladores.TabIndex = 2;
            LblDesarrolladores.Text = "Desarrolladores\r\n";
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Controls.Add(LblTelefonos, 0, 1);
            tableLayoutPanel2.Controls.Add(LblSoporteTecnico, 0, 0);
            tableLayoutPanel2.Dock = DockStyle.Top;
            tableLayoutPanel2.Location = new Point(10, 659);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 2;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Size = new Size(432, 87);
            tableLayoutPanel2.TabIndex = 7;
            // 
            // LblTelefonos
            // 
            LblTelefonos.AutoSize = true;
            LblTelefonos.BackColor = Color.Transparent;
            LblTelefonos.Dock = DockStyle.Left;
            LblTelefonos.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LblTelefonos.ForeColor = Color.Lime;
            LblTelefonos.Location = new Point(3, 36);
            LblTelefonos.Name = "LblTelefonos";
            LblTelefonos.Size = new Size(119, 51);
            LblTelefonos.TabIndex = 6;
            LblTelefonos.Text = "+58 4243642606\r\n+58 4243228841";
            // 
            // LblSoporteTecnico
            // 
            LblSoporteTecnico.AutoSize = true;
            LblSoporteTecnico.Dock = DockStyle.Left;
            LblSoporteTecnico.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblSoporteTecnico.ForeColor = Color.Blue;
            LblSoporteTecnico.Location = new Point(3, 0);
            LblSoporteTecnico.Name = "LblSoporteTecnico";
            LblSoporteTecnico.Size = new Size(257, 36);
            LblSoporteTecnico.TabIndex = 2;
            LblSoporteTecnico.Text = "Contacto de Soporte Técnico\r\n";
            // 
            // AcercaDe
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(19, 19, 19);
            Controls.Add(tableLayoutPanel2);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(TlpInformacion2);
            Controls.Add(TlpInformacion1);
            Controls.Add(TlpDescripcion);
            Controls.Add(PnlSuperior);
            DoubleBuffered = true;
            Name = "AcercaDe";
            Padding = new Padding(10);
            Size = new Size(452, 749);
            ((System.ComponentModel.ISupportInitialize)PnlSuperior).EndInit();
            PnlSuperior.ResumeLayout(false);
            PnlSuperior.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)PicLogo).EndInit();
            TlpDescripcion.ResumeLayout(false);
            TlpDescripcion.PerformLayout();
            PnlTecnologiasUtilizadas.ResumeLayout(false);
            TlpTecnologias.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)PicSqlServer).EndInit();
            ((System.ComponentModel.ISupportInitialize)PicPuntoNet).EndInit();
            ((System.ComponentModel.ISupportInitialize)PicCsharp).EndInit();
            ((System.ComponentModel.ISupportInitialize)PicVisualStudio).EndInit();
            TlpInformacion1.ResumeLayout(false);
            TlpInformacion1.PerformLayout();
            TlpInformacion2.ResumeLayout(false);
            TlpInformacion2.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Krypton.Toolkit.KryptonPanel PnlSuperior;
        private Label LblTitulo;
        private Label LblSubtitulo;
        private PictureBox PicLogo;
        private TableLayoutPanel TlpDescripcion;
        private Label LblDescripcion;
        private Label LblTegnologiasUtilizadas;
        private Panel PnlTecnologiasUtilizadas;
        private PictureBox PicCsharp;
        private PictureBox PicVisualStudio;
        private PictureBox PicPuntoNet;
        private PictureBox PicSqlServer;
        private TableLayoutPanel TlpTecnologias;
        private TableLayoutPanel TlpInformacion1;
        private Label LblWilmerApolinar;
        private TableLayoutPanel TlpInformacion2;
        private Label LblLiderUI;
        private Label LblLideres;
        private Label LblArquitecto;
        private Label LblLiderLogica;
        private TableLayoutPanel tableLayoutPanel1;
        private Label LblDesarrolladorLogica;
        private Label LblDesarrolladorUI;
        private Label LblDesarrolladores;
        private TableLayoutPanel tableLayoutPanel2;
        private Label LblSoporteTecnico;
        private Label LblTelefonos;
    }
}
