namespace Presentacion.Views
{
    partial class EleccionHorarioManual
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
            PnlSuperior = new Krypton.Toolkit.KryptonPanel();
            BtnVolver = new Button();
            BtnAsignaturas = new Krypton.Toolkit.KryptonButton();
            BtnDocentes = new Krypton.Toolkit.KryptonButton();
            LblSeleccion = new Label();
            ((System.ComponentModel.ISupportInitialize)PnlSuperior).BeginInit();
            PnlSuperior.SuspendLayout();
            SuspendLayout();
            // 
            // PnlSuperior
            // 
            PnlSuperior.Controls.Add(BtnVolver);
            PnlSuperior.Dock = DockStyle.Top;
            PnlSuperior.Location = new Point(0, 0);
            PnlSuperior.Margin = new Padding(2);
            PnlSuperior.Name = "PnlSuperior";
            PnlSuperior.Size = new Size(402, 46);
            PnlSuperior.StateCommon.Color1 = Color.FromArgb(1, 0, 138);
            PnlSuperior.StateCommon.Color2 = Color.Blue;
            PnlSuperior.StateCommon.ColorAngle = -160F;
            PnlSuperior.StateCommon.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Dashed;
            PnlSuperior.TabIndex = 2;
            // 
            // BtnVolver
            // 
            BtnVolver.Anchor = AnchorStyles.Right;
            BtnVolver.Cursor = Cursors.Hand;
            BtnVolver.Image = Properties.Resources.volver;
            BtnVolver.Location = new Point(359, 11);
            BtnVolver.Margin = new Padding(2);
            BtnVolver.Name = "BtnVolver";
            BtnVolver.Size = new Size(22, 23);
            BtnVolver.TabIndex = 10;
            BtnVolver.UseVisualStyleBackColor = true;
            BtnVolver.Click += BtnVolver_Click;
            // 
            // BtnAsignaturas
            // 
            BtnAsignaturas.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom1;
            BtnAsignaturas.Cursor = Cursors.Hand;
            BtnAsignaturas.Location = new Point(45, 167);
            BtnAsignaturas.Margin = new Padding(2);
            BtnAsignaturas.Name = "BtnAsignaturas";
            BtnAsignaturas.OverrideDefault.Back.Color1 = Color.FromArgb(85, 184, 248);
            BtnAsignaturas.OverrideDefault.Back.Color2 = Color.FromArgb(29, 62, 175);
            BtnAsignaturas.PaletteMode = Krypton.Toolkit.PaletteMode.ProfessionalSystem;
            BtnAsignaturas.Size = new Size(133, 30);
            BtnAsignaturas.StateCommon.Back.Color1 = Color.FromArgb(29, 62, 175);
            BtnAsignaturas.StateCommon.Back.Color2 = Color.FromArgb(85, 184, 248);
            BtnAsignaturas.StateCommon.Back.ColorAngle = -3F;
            BtnAsignaturas.StateCommon.Border.GraphicsHint = Krypton.Toolkit.PaletteGraphicsHint.AntiAlias;
            BtnAsignaturas.StateCommon.Border.Rounding = 11F;
            BtnAsignaturas.StateCommon.Content.ShortText.Color1 = Color.Black;
            BtnAsignaturas.StateCommon.Content.ShortText.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnAsignaturas.StatePressed.Back.Color1 = Color.Navy;
            BtnAsignaturas.StatePressed.Back.Color2 = Color.DodgerBlue;
            BtnAsignaturas.TabIndex = 24;
            BtnAsignaturas.Values.DropDownArrowColor = Color.Empty;
            BtnAsignaturas.Values.Text = "Asignaturas";
            BtnAsignaturas.Click += BtnAsignaturas_Click;
            // 
            // BtnDocentes
            // 
            BtnDocentes.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom1;
            BtnDocentes.Cursor = Cursors.Hand;
            BtnDocentes.Location = new Point(226, 167);
            BtnDocentes.Margin = new Padding(2);
            BtnDocentes.Name = "BtnDocentes";
            BtnDocentes.OverrideDefault.Back.Color1 = Color.FromArgb(85, 184, 248);
            BtnDocentes.OverrideDefault.Back.Color2 = Color.FromArgb(29, 62, 175);
            BtnDocentes.PaletteMode = Krypton.Toolkit.PaletteMode.ProfessionalSystem;
            BtnDocentes.Size = new Size(133, 30);
            BtnDocentes.StateCommon.Back.Color1 = Color.FromArgb(29, 62, 175);
            BtnDocentes.StateCommon.Back.Color2 = Color.FromArgb(85, 184, 248);
            BtnDocentes.StateCommon.Back.ColorAngle = -3F;
            BtnDocentes.StateCommon.Border.GraphicsHint = Krypton.Toolkit.PaletteGraphicsHint.AntiAlias;
            BtnDocentes.StateCommon.Border.Rounding = 11F;
            BtnDocentes.StateCommon.Content.ShortText.Color1 = Color.Black;
            BtnDocentes.StateCommon.Content.ShortText.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnDocentes.StatePressed.Back.Color1 = Color.Navy;
            BtnDocentes.StatePressed.Back.Color2 = Color.DodgerBlue;
            BtnDocentes.TabIndex = 25;
            BtnDocentes.Values.DropDownArrowColor = Color.Empty;
            BtnDocentes.Values.Text = "Docentes";
            BtnDocentes.Click += BtnDocentes_Click;
            // 
            // LblSeleccion
            // 
            LblSeleccion.BackColor = Color.Transparent;
            LblSeleccion.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblSeleccion.ForeColor = Color.Black;
            LblSeleccion.Location = new Point(0, 96);
            LblSeleccion.Margin = new Padding(2, 0, 2, 0);
            LblSeleccion.Name = "LblSeleccion";
            LblSeleccion.Size = new Size(402, 26);
            LblSeleccion.TabIndex = 26;
            LblSeleccion.Text = "Por favor escoja un tipo de horario:\r\n";
            LblSeleccion.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ElegirOpcionHorario
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(LblSeleccion);
            Controls.Add(BtnDocentes);
            Controls.Add(BtnAsignaturas);
            Controls.Add(PnlSuperior);
            DoubleBuffered = true;
            Name = "ElegirOpcionHorario";
            Size = new Size(402, 265);
            ((System.ComponentModel.ISupportInitialize)PnlSuperior).EndInit();
            PnlSuperior.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Krypton.Toolkit.KryptonPanel PnlSuperior;
        private Krypton.Toolkit.KryptonButton BtnAsignaturas;
        private Krypton.Toolkit.KryptonButton BtnDocentes;
        private Label LblSeleccion;
        private Button BtnVolver;
    }
}
