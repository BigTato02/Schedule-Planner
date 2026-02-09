namespace Presentacion.Views
{
    partial class UC_HorarioDisponibilidad
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvHorario = new DataGridView();
            pnlLeyenda = new Panel();
            lblInstructivo = new Label();
            LblVerde = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvHorario).BeginInit();
            pnlLeyenda.SuspendLayout();
            SuspendLayout();
            // 
            // dgvHorario
            // 
            dgvHorario.AllowUserToAddRows = false;
            dgvHorario.AllowUserToDeleteRows = false;
            dgvHorario.BackgroundColor = Color.White;
            dgvHorario.BorderStyle = BorderStyle.None;
            dgvHorario.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHorario.Dock = DockStyle.Fill;
            dgvHorario.EnableHeadersVisualStyles = false;
            dgvHorario.Location = new Point(0, 53);
            dgvHorario.Margin = new Padding(3, 4, 3, 4);
            dgvHorario.Name = "dgvHorario";
            dgvHorario.RowHeadersVisible = false;
            dgvHorario.RowHeadersWidth = 51;
            dgvHorario.Size = new Size(686, 614);
            dgvHorario.TabIndex = 0;
            // 
            // pnlLeyenda
            // 
            pnlLeyenda.Controls.Add(lblInstructivo);
            pnlLeyenda.Controls.Add(LblVerde);
            pnlLeyenda.Dock = DockStyle.Top;
            pnlLeyenda.Location = new Point(0, 0);
            pnlLeyenda.Margin = new Padding(3, 4, 3, 4);
            pnlLeyenda.Name = "pnlLeyenda";
            pnlLeyenda.Size = new Size(686, 53);
            pnlLeyenda.TabIndex = 1;
            // 
            // lblInstructivo
            // 
            lblInstructivo.AutoSize = true;
            lblInstructivo.Font = new Font("Segoe UI", 9F);
            lblInstructivo.Location = new Point(11, 13);
            lblInstructivo.Name = "lblInstructivo";
            lblInstructivo.Size = new Size(370, 20);
            lblInstructivo.TabIndex = 0;
            lblInstructivo.Text = "Haga CLICK en las celdas para cambiar disponibilidad:";
            // 
            // LblVerde
            // 
            LblVerde.BackColor = Color.FromArgb(46, 204, 113);
            LblVerde.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            LblVerde.ForeColor = Color.White;
            LblVerde.Location = new Point(389, 6);
            LblVerde.Name = "LblVerde";
            LblVerde.Size = new Size(137, 40);
            LblVerde.TabIndex = 1;
            LblVerde.Text = " DISPONIBLE ";
            LblVerde.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // UC_HorarioDisponibilidad
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvHorario);
            Controls.Add(pnlLeyenda);
            Margin = new Padding(3, 4, 3, 4);
            Name = "UC_HorarioDisponibilidad";
            Size = new Size(686, 667);
            ((System.ComponentModel.ISupportInitialize)dgvHorario).EndInit();
            pnlLeyenda.ResumeLayout(false);
            pnlLeyenda.PerformLayout();
            ResumeLayout(false);
        }

        private System.Windows.Forms.DataGridView dgvHorario;
        private System.Windows.Forms.Panel pnlLeyenda;
        private System.Windows.Forms.Label lblInstructivo;
        private System.Windows.Forms.Label LblVerde;
        // private System.Windows.Forms.Label lblRojo;
    }
}
