namespace Presentacion.Views
{
    partial class EditarDocentes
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
            components = new System.ComponentModel.Container();
            ucHorario = new UC_HorarioDisponibilidad();
            TlpPrincipal = new TableLayoutPanel();
            PnlSuperior = new Krypton.Toolkit.KryptonPanel();
            BtnVolver = new Button();
            LblTitulo = new Label();
            PnlContenedor = new Krypton.Toolkit.KryptonPanel();
            TlpContenedorDeCampos = new TableLayoutPanel();
            TxtApellido = new TextBox();
            LblNombre = new Label();
            LblApellido = new Label();
            TxtNombre = new TextBox();
            LblEstado = new Label();
            BtnConfirmar = new Krypton.Toolkit.KryptonButton();
            ErrValidar = new ErrorProvider(components);
            TlpPrincipal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)PnlSuperior).BeginInit();
            PnlSuperior.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)PnlContenedor).BeginInit();
            PnlContenedor.SuspendLayout();
            TlpContenedorDeCampos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ErrValidar).BeginInit();
            SuspendLayout();
            // 
            // ucHorario
            // 
            ucHorario.Dock = DockStyle.Fill;
            ucHorario.Location = new Point(442, 60);
            ucHorario.Margin = new Padding(3, 4, 3, 4);
            ucHorario.Name = "ucHorario";
            TlpPrincipal.SetRowSpan(ucHorario, 3);
            ucHorario.Size = new Size(654, 536);
            ucHorario.TabIndex = 13;
            // 
            // TlpPrincipal
            // 
            TlpPrincipal.AutoSize = true;
            TlpPrincipal.BackColor = Color.White;
            TlpPrincipal.ColumnCount = 2;
            TlpPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            TlpPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            TlpPrincipal.Controls.Add(PnlSuperior, 0, 0);
            TlpPrincipal.Controls.Add(PnlContenedor, 0, 2);
            TlpPrincipal.Controls.Add(LblEstado, 0, 3);
            TlpPrincipal.Controls.Add(ucHorario, 1, 2);
            TlpPrincipal.Controls.Add(BtnConfirmar, 0, 4);
            TlpPrincipal.Dock = DockStyle.Fill;
            TlpPrincipal.Location = new Point(0, 0);
            TlpPrincipal.Margin = new Padding(0);
            TlpPrincipal.Name = "TlpPrincipal";
            TlpPrincipal.RowCount = 5;
            TlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            TlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 16F));
            TlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 66.6666641F));
            TlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 11.1111116F));
            TlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 22.2222233F));
            TlpPrincipal.Size = new Size(1099, 600);
            TlpPrincipal.TabIndex = 13;
            // 
            // PnlSuperior
            // 
            TlpPrincipal.SetColumnSpan(PnlSuperior, 2);
            PnlSuperior.Controls.Add(BtnVolver);
            PnlSuperior.Controls.Add(LblTitulo);
            PnlSuperior.Dock = DockStyle.Top;
            PnlSuperior.Location = new Point(0, 0);
            PnlSuperior.Margin = new Padding(0);
            PnlSuperior.Name = "PnlSuperior";
            PnlSuperior.Size = new Size(1099, 34);
            PnlSuperior.StateCommon.Color1 = Color.FromArgb(1, 0, 138);
            PnlSuperior.StateCommon.Color2 = Color.Blue;
            PnlSuperior.StateCommon.ColorAngle = -160F;
            PnlSuperior.StateCommon.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Dashed;
            PnlSuperior.TabIndex = 1;
            PnlSuperior.MouseDown += PnlSuperior_MouseDown;
            // 
            // BtnVolver
            // 
            BtnVolver.Anchor = AnchorStyles.Right;
            BtnVolver.Cursor = Cursors.Hand;
            BtnVolver.Image = Properties.Resources.volver;
            BtnVolver.Location = new Point(1062, 5);
            BtnVolver.Margin = new Padding(2, 3, 2, 3);
            BtnVolver.Name = "BtnVolver";
            BtnVolver.Size = new Size(22, 23);
            BtnVolver.TabIndex = 9;
            BtnVolver.UseVisualStyleBackColor = true;
            BtnVolver.Click += BtnVolver_Click;
            // 
            // LblTitulo
            // 
            LblTitulo.Anchor = AnchorStyles.Left;
            LblTitulo.AutoSize = true;
            LblTitulo.BackColor = Color.Transparent;
            LblTitulo.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblTitulo.ForeColor = Color.White;
            LblTitulo.Location = new Point(25, 5);
            LblTitulo.Margin = new Padding(2, 0, 2, 0);
            LblTitulo.Name = "LblTitulo";
            LblTitulo.Size = new Size(151, 25);
            LblTitulo.TabIndex = 1;
            LblTitulo.Text = "Editar Docentes";
            // 
            // PnlContenedor
            // 
            PnlContenedor.AutoSize = true;
            PnlContenedor.Controls.Add(TlpContenedorDeCampos);
            PnlContenedor.Dock = DockStyle.Fill;
            PnlContenedor.Location = new Point(2, 59);
            PnlContenedor.Margin = new Padding(2, 3, 2, 3);
            PnlContenedor.Name = "PnlContenedor";
            PnlContenedor.Size = new Size(435, 356);
            PnlContenedor.StateCommon.Color1 = Color.White;
            PnlContenedor.StateCommon.Color2 = Color.White;
            PnlContenedor.TabIndex = 2;
            // 
            // TlpContenedorDeCampos
            // 
            TlpContenedorDeCampos.AutoSize = true;
            TlpContenedorDeCampos.ColumnCount = 1;
            TlpContenedorDeCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            TlpContenedorDeCampos.Controls.Add(TxtApellido, 0, 3);
            TlpContenedorDeCampos.Controls.Add(LblNombre, 0, 0);
            TlpContenedorDeCampos.Controls.Add(LblApellido, 0, 2);
            TlpContenedorDeCampos.Controls.Add(TxtNombre, 0, 1);
            TlpContenedorDeCampos.Dock = DockStyle.Fill;
            TlpContenedorDeCampos.Location = new Point(0, 0);
            TlpContenedorDeCampos.Margin = new Padding(2, 3, 2, 3);
            TlpContenedorDeCampos.Name = "TlpContenedorDeCampos";
            TlpContenedorDeCampos.RowCount = 4;
            TlpContenedorDeCampos.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            TlpContenedorDeCampos.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            TlpContenedorDeCampos.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            TlpContenedorDeCampos.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            TlpContenedorDeCampos.Size = new Size(435, 356);
            TlpContenedorDeCampos.TabIndex = 0;
            // 
            // TxtApellido
            // 
            TxtApellido.Anchor = AnchorStyles.None;
            TxtApellido.BackColor = Color.White;
            TxtApellido.BorderStyle = BorderStyle.FixedSingle;
            TxtApellido.Cursor = Cursors.Hand;
            TxtApellido.ForeColor = Color.Black;
            TxtApellido.Location = new Point(129, 298);
            TxtApellido.Margin = new Padding(2, 3, 2, 3);
            TxtApellido.Name = "TxtApellido";
            TxtApellido.PlaceholderText = "Apellido";
            TxtApellido.Size = new Size(176, 27);
            TxtApellido.TabIndex = 12;
            // 
            // LblNombre
            // 
            LblNombre.Anchor = AnchorStyles.Bottom;
            LblNombre.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblNombre.ForeColor = Color.Black;
            LblNombre.Location = new Point(125, 62);
            LblNombre.Margin = new Padding(2, 0, 2, 0);
            LblNombre.Name = "LblNombre";
            LblNombre.Size = new Size(184, 27);
            LblNombre.TabIndex = 8;
            LblNombre.Text = "Ingrese nombres:";
            LblNombre.TextAlign = ContentAlignment.BottomCenter;
            // 
            // LblApellido
            // 
            LblApellido.Anchor = AnchorStyles.Bottom;
            LblApellido.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblApellido.ForeColor = Color.Black;
            LblApellido.Location = new Point(125, 240);
            LblApellido.Margin = new Padding(2, 0, 2, 0);
            LblApellido.Name = "LblApellido";
            LblApellido.Size = new Size(184, 27);
            LblApellido.TabIndex = 9;
            LblApellido.Text = "Ingrese apellidos:";
            LblApellido.TextAlign = ContentAlignment.BottomCenter;
            // 
            // TxtNombre
            // 
            TxtNombre.Anchor = AnchorStyles.None;
            TxtNombre.BackColor = Color.White;
            TxtNombre.BorderStyle = BorderStyle.FixedSingle;
            TxtNombre.Cursor = Cursors.Hand;
            TxtNombre.ForeColor = Color.Black;
            TxtNombre.Location = new Point(129, 120);
            TxtNombre.Margin = new Padding(2, 3, 2, 3);
            TxtNombre.Name = "TxtNombre";
            TxtNombre.PlaceholderText = "Nombre";
            TxtNombre.Size = new Size(176, 27);
            TxtNombre.TabIndex = 11;
            // 
            // LblEstado
            // 
            LblEstado.Anchor = AnchorStyles.None;
            LblEstado.AutoSize = true;
            LblEstado.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblEstado.ForeColor = Color.Black;
            LblEstado.Location = new Point(193, 439);
            LblEstado.Margin = new Padding(2, 0, 2, 0);
            LblEstado.Name = "LblEstado";
            LblEstado.Size = new Size(52, 18);
            LblEstado.TabIndex = 12;
            LblEstado.Text = "label1";
            LblEstado.TextAlign = ContentAlignment.MiddleCenter;
            LblEstado.Visible = false;
            // 
            // BtnConfirmar
            // 
            BtnConfirmar.Anchor = AnchorStyles.Top;
            BtnConfirmar.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom1;
            BtnConfirmar.Cursor = Cursors.Hand;
            BtnConfirmar.Location = new Point(139, 481);
            BtnConfirmar.Margin = new Padding(2, 3, 2, 3);
            BtnConfirmar.Name = "BtnConfirmar";
            BtnConfirmar.OverrideDefault.Back.Color1 = Color.FromArgb(85, 184, 248);
            BtnConfirmar.OverrideDefault.Back.Color2 = Color.FromArgb(29, 62, 175);
            BtnConfirmar.PaletteMode = Krypton.Toolkit.PaletteMode.ProfessionalSystem;
            BtnConfirmar.Size = new Size(160, 27);
            BtnConfirmar.StateCommon.Back.Color1 = Color.FromArgb(29, 62, 175);
            BtnConfirmar.StateCommon.Back.Color2 = Color.FromArgb(85, 184, 248);
            BtnConfirmar.StateCommon.Back.ColorAngle = -3F;
            BtnConfirmar.StateCommon.Border.GraphicsHint = Krypton.Toolkit.PaletteGraphicsHint.AntiAlias;
            BtnConfirmar.StateCommon.Border.Rounding = 11F;
            BtnConfirmar.StateCommon.Content.ShortText.Color1 = Color.Black;
            BtnConfirmar.StateCommon.Content.ShortText.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnConfirmar.StatePressed.Back.Color1 = Color.Navy;
            BtnConfirmar.StatePressed.Back.Color2 = Color.DodgerBlue;
            BtnConfirmar.TabIndex = 11;
            BtnConfirmar.Values.DropDownArrowColor = Color.Empty;
            BtnConfirmar.Values.Text = "Confirmar";
            BtnConfirmar.Click += BtnConfirmar_Click;
            // 
            // ErrValidar
            // 
            ErrValidar.ContainerControl = this;
            // 
            // EditarDocentes
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(TlpPrincipal);
            Margin = new Padding(2, 3, 2, 3);
            Name = "EditarDocentes";
            Size = new Size(1099, 600);
            Load += EditarDocentes_Load;
            TlpPrincipal.ResumeLayout(false);
            TlpPrincipal.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)PnlSuperior).EndInit();
            PnlSuperior.ResumeLayout(false);
            PnlSuperior.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)PnlContenedor).EndInit();
            PnlContenedor.ResumeLayout(false);
            PnlContenedor.PerformLayout();
            TlpContenedorDeCampos.ResumeLayout(false);
            TlpContenedorDeCampos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ErrValidar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel TlpPrincipal;
        private Krypton.Toolkit.KryptonPanel PnlSuperior;
        private Label LblTitulo;
        private Krypton.Toolkit.KryptonPanel PnlContenedor;
        private TableLayoutPanel TlpContenedorDeCampos;
        private TextBox TxtApellido;
        private Label LblNombre;
        private Label LblApellido;
        private TextBox TxtNombre;
        private Krypton.Toolkit.KryptonButton BtnConfirmar;
        private Label LblEstado;
        private Button BtnVolver;
        private ErrorProvider ErrValidar;
        public UC_HorarioDisponibilidad ucHorario; // Public for access if needed, or private.
    }
}
