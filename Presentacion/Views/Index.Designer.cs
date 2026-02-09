namespace Presentacion.Views
{
    partial class Index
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Index));
            PnlSuperior = new Krypton.Toolkit.KryptonPanel();
            LblTitulo = new Label();
            PnlSeparacion = new Panel();
            TlpLogo = new TableLayoutPanel();
            PicLogo = new PictureBox();
            TlpDateTime = new TableLayoutPanel();
            LblFecha = new Label();
            LblHora = new Label();
            ((System.ComponentModel.ISupportInitialize)PnlSuperior).BeginInit();
            PnlSuperior.SuspendLayout();
            TlpLogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)PicLogo).BeginInit();
            TlpDateTime.SuspendLayout();
            SuspendLayout();
            // 
            // PnlSuperior
            // 
            PnlSuperior.Controls.Add(LblTitulo);
            PnlSuperior.Dock = DockStyle.Top;
            PnlSuperior.Location = new Point(10, 10);
            PnlSuperior.Name = "PnlSuperior";
            PnlSuperior.Size = new Size(373, 71);
            PnlSuperior.StateCommon.Color1 = Color.FromArgb(1, 0, 138);
            PnlSuperior.StateCommon.Color2 = Color.Blue;
            PnlSuperior.StateCommon.ColorAngle = -160F;
            PnlSuperior.StateCommon.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Dashed;
            PnlSuperior.TabIndex = 0;
            // 
            // LblTitulo
            // 
            LblTitulo.AutoSize = true;
            LblTitulo.BackColor = Color.Transparent;
            LblTitulo.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblTitulo.ForeColor = Color.White;
            LblTitulo.Location = new Point(17, 19);
            LblTitulo.Name = "LblTitulo";
            LblTitulo.Size = new Size(293, 32);
            LblTitulo.TabIndex = 1;
            LblTitulo.Text = "Planificador de Horarios";
            // 
            // PnlSeparacion
            // 
            PnlSeparacion.Dock = DockStyle.Top;
            PnlSeparacion.Location = new Point(10, 81);
            PnlSeparacion.Name = "PnlSeparacion";
            PnlSeparacion.Size = new Size(373, 50);
            PnlSeparacion.TabIndex = 1;
            // 
            // TlpLogo
            // 
            TlpLogo.ColumnCount = 1;
            TlpLogo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            TlpLogo.Controls.Add(PicLogo, 0, 0);
            TlpLogo.Dock = DockStyle.Top;
            TlpLogo.Location = new Point(10, 131);
            TlpLogo.Name = "TlpLogo";
            TlpLogo.RowCount = 1;
            TlpLogo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            TlpLogo.Size = new Size(373, 321);
            TlpLogo.TabIndex = 2;
            // 
            // PicLogo
            // 
            PicLogo.Dock = DockStyle.Fill;
            PicLogo.Image = (Image)resources.GetObject("PicLogo.Image");
            PicLogo.Location = new Point(3, 3);
            PicLogo.Name = "PicLogo";
            PicLogo.Size = new Size(367, 315);
            PicLogo.SizeMode = PictureBoxSizeMode.Zoom;
            PicLogo.TabIndex = 0;
            PicLogo.TabStop = false;
            // 
            // TlpDateTime
            // 
            TlpDateTime.AutoSize = true;
            TlpDateTime.ColumnCount = 3;
            TlpDateTime.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 50F));
            TlpDateTime.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            TlpDateTime.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 50F));
            TlpDateTime.Controls.Add(LblFecha, 1, 1);
            TlpDateTime.Controls.Add(LblHora, 1, 0);
            TlpDateTime.Dock = DockStyle.Top;
            TlpDateTime.Location = new Point(10, 452);
            TlpDateTime.Name = "TlpDateTime";
            TlpDateTime.RowCount = 2;
            TlpDateTime.RowStyles.Add(new RowStyle());
            TlpDateTime.RowStyles.Add(new RowStyle());
            TlpDateTime.Size = new Size(373, 78);
            TlpDateTime.TabIndex = 3;
            // 
            // LblFecha
            // 
            LblFecha.AutoSize = true;
            LblFecha.Dock = DockStyle.Fill;
            LblFecha.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblFecha.ForeColor = Color.Black;
            LblFecha.Location = new Point(53, 48);
            LblFecha.Name = "LblFecha";
            LblFecha.Size = new Size(267, 30);
            LblFecha.TabIndex = 1;
            LblFecha.Text = "label2";
            LblFecha.TextAlign = ContentAlignment.TopCenter;
            // 
            // LblHora
            // 
            LblHora.AutoSize = true;
            LblHora.Dock = DockStyle.Fill;
            LblHora.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblHora.ForeColor = Color.Black;
            LblHora.Location = new Point(53, 0);
            LblHora.Name = "LblHora";
            LblHora.Size = new Size(267, 48);
            LblHora.TabIndex = 0;
            LblHora.Text = "label1";
            LblHora.TextAlign = ContentAlignment.BottomCenter;
            // 
            // Index
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.White;
            Controls.Add(TlpDateTime);
            Controls.Add(TlpLogo);
            Controls.Add(PnlSeparacion);
            Controls.Add(PnlSuperior);
            Name = "Index";
            Padding = new Padding(10);
            Size = new Size(393, 477);
            Resize += Index_Resize;
            ((System.ComponentModel.ISupportInitialize)PnlSuperior).EndInit();
            PnlSuperior.ResumeLayout(false);
            PnlSuperior.PerformLayout();
            TlpLogo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)PicLogo).EndInit();
            TlpDateTime.ResumeLayout(false);
            TlpDateTime.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Krypton.Toolkit.KryptonPanel PnlSuperior;
        private Label LblTitulo;
        private Panel PnlSeparacion;
        private TableLayoutPanel TlpLogo;
        private PictureBox PicLogo;
        private TableLayoutPanel TlpDateTime;
        private Label LblFecha;
        private Label LblHora;
    }
}
