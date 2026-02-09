namespace Presentacion.Views
{
    partial class CierreDeSesion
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
            LblPregunta = new Label();
            BtnAceptar = new Krypton.Toolkit.KryptonButton();
            BtnCancelar = new Krypton.Toolkit.KryptonButton();
            ((System.ComponentModel.ISupportInitialize)PnlSuperior).BeginInit();
            SuspendLayout();
            // 
            // PnlSuperior
            // 
            PnlSuperior.Dock = DockStyle.Top;
            PnlSuperior.Location = new Point(0, 0);
            PnlSuperior.Name = "PnlSuperior";
            PnlSuperior.Size = new Size(326, 39);
            PnlSuperior.StateCommon.Color1 = Color.FromArgb(1, 0, 138);
            PnlSuperior.StateCommon.Color2 = Color.Blue;
            PnlSuperior.StateCommon.ColorAngle = -160F;
            PnlSuperior.StateCommon.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Dashed;
            PnlSuperior.TabIndex = 1;
            PnlSuperior.MouseDown += PnlSuperior_MouseDown;
            // 
            // LblPregunta
            // 
            LblPregunta.BackColor = Color.Transparent;
            LblPregunta.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblPregunta.ForeColor = Color.Black;
            LblPregunta.Location = new Point(0, 58);
            LblPregunta.Name = "LblPregunta";
            LblPregunta.Size = new Size(326, 32);
            LblPregunta.TabIndex = 1;
            LblPregunta.Text = "¿Desea cerrar sesión?";
            LblPregunta.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // BtnAceptar
            // 
            BtnAceptar.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom1;
            BtnAceptar.Cursor = Cursors.Hand;
            BtnAceptar.Location = new Point(183, 118);
            BtnAceptar.Name = "BtnAceptar";
            BtnAceptar.OverrideDefault.Back.Color1 = Color.FromArgb(85, 184, 248);
            BtnAceptar.OverrideDefault.Back.Color2 = Color.FromArgb(29, 62, 175);
            BtnAceptar.PaletteMode = Krypton.Toolkit.PaletteMode.ProfessionalSystem;
            BtnAceptar.Size = new Size(99, 33);
            BtnAceptar.StateCommon.Back.Color1 = Color.FromArgb(29, 62, 175);
            BtnAceptar.StateCommon.Back.Color2 = Color.FromArgb(85, 184, 248);
            BtnAceptar.StateCommon.Back.ColorAngle = -3F;
            BtnAceptar.StateCommon.Border.GraphicsHint = Krypton.Toolkit.PaletteGraphicsHint.AntiAlias;
            BtnAceptar.StateCommon.Border.Rounding = 11F;
            BtnAceptar.StateCommon.Content.ShortText.Color1 = Color.Black;
            BtnAceptar.StateCommon.Content.ShortText.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnAceptar.StatePressed.Back.Color1 = Color.Navy;
            BtnAceptar.StatePressed.Back.Color2 = Color.DodgerBlue;
            BtnAceptar.TabIndex = 22;
            BtnAceptar.Values.DropDownArrowColor = Color.Empty;
            BtnAceptar.Values.Text = "Aceptar";
            BtnAceptar.Click += BtnAceptar_Click;
            // 
            // BtnCancelar
            // 
            BtnCancelar.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom1;
            BtnCancelar.Cursor = Cursors.Hand;
            BtnCancelar.Location = new Point(42, 118);
            BtnCancelar.Name = "BtnCancelar";
            BtnCancelar.OverrideDefault.Back.Color1 = Color.FromArgb(85, 184, 248);
            BtnCancelar.OverrideDefault.Back.Color2 = Color.FromArgb(29, 62, 175);
            BtnCancelar.PaletteMode = Krypton.Toolkit.PaletteMode.ProfessionalSystem;
            BtnCancelar.Size = new Size(99, 33);
            BtnCancelar.StateCommon.Back.Color1 = Color.FromArgb(29, 62, 175);
            BtnCancelar.StateCommon.Back.Color2 = Color.FromArgb(85, 184, 248);
            BtnCancelar.StateCommon.Back.ColorAngle = -3F;
            BtnCancelar.StateCommon.Border.GraphicsHint = Krypton.Toolkit.PaletteGraphicsHint.AntiAlias;
            BtnCancelar.StateCommon.Border.Rounding = 11F;
            BtnCancelar.StateCommon.Content.ShortText.Color1 = Color.Black;
            BtnCancelar.StateCommon.Content.ShortText.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnCancelar.StatePressed.Back.Color1 = Color.Navy;
            BtnCancelar.StatePressed.Back.Color2 = Color.DodgerBlue;
            BtnCancelar.TabIndex = 23;
            BtnCancelar.Values.DropDownArrowColor = Color.Empty;
            BtnCancelar.Values.Text = "Cancelar";
            BtnCancelar.Click += BtnCancelar_Click;
            // 
            // CierreDeSesion
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(BtnCancelar);
            Controls.Add(BtnAceptar);
            Controls.Add(LblPregunta);
            Controls.Add(PnlSuperior);
            Name = "CierreDeSesion";
            Size = new Size(326, 186);
            ((System.ComponentModel.ISupportInitialize)PnlSuperior).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Krypton.Toolkit.KryptonPanel PnlSuperior;
        private Label LblPregunta;
        private Krypton.Toolkit.KryptonButton BtnAceptar;
        private Krypton.Toolkit.KryptonButton BtnCancelar;
    }
}
