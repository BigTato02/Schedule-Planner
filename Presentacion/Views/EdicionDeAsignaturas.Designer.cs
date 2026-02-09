namespace Presentacion.Views
{
    partial class EdicionDeAsignaturas
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            PnlContenedor = new Krypton.Toolkit.KryptonPanel();
            ((System.ComponentModel.ISupportInitialize)PnlContenedor).BeginInit();
            SuspendLayout();
            // 
            // PnlContenedor
            // 
            PnlContenedor.Dock = DockStyle.Fill;
            PnlContenedor.Location = new Point(0, 0);
            PnlContenedor.Margin = new Padding(2, 2, 2, 2);
            PnlContenedor.Name = "PnlContenedor";
            PnlContenedor.Size = new Size(420, 333);
            PnlContenedor.StateCommon.Color1 = Color.White;
            PnlContenedor.StateCommon.Color2 = Color.White;
            PnlContenedor.TabIndex = 0;
            // 
            // EdicionDeAsignaturas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(420, 333);
            Controls.Add(PnlContenedor);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(2, 2, 2, 2);
            Name = "EdicionDeAsignaturas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "EdicionDeAsignaturas";
            Load += EdicionDeAsignaturas_Load;
            ((System.ComponentModel.ISupportInitialize)PnlContenedor).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Krypton.Toolkit.KryptonPanel PnlContenedor;
    }
}