namespace Presentacion.Views
{
    partial class AggAsignaturas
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
            PnlContenedor.Location = new Point(-1, -1);
            PnlContenedor.Margin = new Padding(2);
            PnlContenedor.Name = "PnlContenedor";
            PnlContenedor.Size = new Size(515, 423);
            PnlContenedor.StateCommon.Color1 = Color.White;
            PnlContenedor.StateCommon.Color2 = Color.White;
            PnlContenedor.TabIndex = 1;
            // 
            // AggAsignaturas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(515, 423);
            Controls.Add(PnlContenedor);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.None;
            Name = "AggAsignaturas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AggAsignaturas";
            Load += AggAsignaturas_Load;
            ((System.ComponentModel.ISupportInitialize)PnlContenedor).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Krypton.Toolkit.KryptonPanel PnlContenedor;
    }
}