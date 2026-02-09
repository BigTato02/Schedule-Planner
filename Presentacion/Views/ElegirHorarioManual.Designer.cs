namespace Presentacion.Views
{
    partial class ElegirHorarioManual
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
            PnlContenedor = new Panel();
            SuspendLayout();
            // 
            // PnlContenedor
            // 
            PnlContenedor.Location = new Point(0, 0);
            PnlContenedor.Name = "PnlContenedor";
            PnlContenedor.Size = new Size(402, 265);
            PnlContenedor.TabIndex = 0;
            // 
            // ElegirHorarioManual
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(402, 265);
            Controls.Add(PnlContenedor);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.None;
            Name = "ElegirHorarioManual";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ElegirHorarioManual";
            Load += ElegirHorarioManual_Load;
            ResumeLayout(false);
        }

        #endregion

        private Panel PnlContenedor;
    }
}