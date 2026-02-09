using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Logica;
using Entidades;

namespace Presentacion.Views
{
    public partial class UC_HorarioDisponibilidad : UserControl
    {
        #region Variables y Propiedades
        // Referencia lógica y configuración de colores
        private readonly L_Disponibilidad _lDisponibilidad = new L_Disponibilidad();
        private readonly Color COLOR_DISPONIBLE = Color.FromArgb(46, 204, 113); 
        private readonly Color COLOR_NO_DISPONIBLE = Color.WhiteSmoke;
        #endregion

        #region Constructor
        // Configuración inicial
        public UC_HorarioDisponibilidad()
        {
            InitializeComponent();
            ConfigurarGrilla();
            dgvHorario.CellClick += DgvHorario_CellClick;
        }
        #endregion

        #region Eventos
        // Interacción con la grilla
        private void DgvHorario_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 1) return; 

            var cell = dgvHorario.Rows[e.RowIndex].Cells[e.ColumnIndex];
            
            if (cell.Style.BackColor == COLOR_DISPONIBLE)
            {
                cell.Style.BackColor = COLOR_NO_DISPONIBLE;
            }
            else
            {
                cell.Style.BackColor = COLOR_DISPONIBLE;
            }
            dgvHorario.ClearSelection();
        }
        #endregion

        #region Métodos Privados
        // Configuración visual de la grilla
        private void ConfigurarGrilla()
        {
            dgvHorario.Columns.Clear();
            dgvHorario.Rows.Clear();

            dgvHorario.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 51, 102);
            dgvHorario.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvHorario.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvHorario.ColumnHeadersHeight = 35;
            dgvHorario.DefaultCellStyle.SelectionBackColor = Color.Transparent; 
            dgvHorario.DefaultCellStyle.SelectionForeColor = Color.Black;

            dgvHorario.Columns.Add("Bloque", "Hora");
            dgvHorario.Columns["Bloque"].Width = 100;
            dgvHorario.Columns["Bloque"].ReadOnly = true;

            string[] dias = { "Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado" };
            foreach (var dia in dias)
            {
                var colIndex = dgvHorario.Columns.Add(dia, dia.ToUpper());
                dgvHorario.Columns[colIndex].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgvHorario.Columns[colIndex].SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            TimeSpan horaActual = new TimeSpan(7, 0, 0);
            for (int i = 1; i <= 14; i++)
            {
                TimeSpan finBloque = horaActual.Add(new TimeSpan(0, 45, 0));
                string etiqueta = $"{horaActual:hh\\:mm} - {finBloque:hh\\:mm}";
                
                int rowIndex = dgvHorario.Rows.Add(etiqueta);
                dgvHorario.Rows[rowIndex].Height = 30;
                dgvHorario.Rows[rowIndex].Cells[0].Style.BackColor = Color.FromArgb(235, 245, 251); 
                dgvHorario.Rows[rowIndex].Tag = new Tuple<TimeSpan, TimeSpan>(horaActual, finBloque);

                for (int c=1; c < dgvHorario.Columns.Count; c++)
                {
                    dgvHorario.Rows[rowIndex].Cells[c].Style.BackColor = COLOR_NO_DISPONIBLE;
                }

                horaActual = finBloque;
            }

            dgvHorario.ClearSelection();
        }
        #endregion

        #region Métodos Públicos
        // Métodos accesibles desde otros formularios para cargar/guardar
        public void CargarDisponibilidad(int cedula)
        {
            foreach (DataGridViewRow row in dgvHorario.Rows)
                for (int c = 1; c < dgvHorario.Columns.Count; c++)
                    row.Cells[c].Style.BackColor = COLOR_NO_DISPONIBLE;

            var bloques = _lDisponibilidad.GetDisponibilidadPorDocente(cedula);
            
            foreach(var b in bloques)
            {
                int colIndex = -1;
                switch (b.DiaSemana)
                {
                    case "Lunes": colIndex = 1; break;
                    case "Martes": colIndex = 2; break;
                    case "Miércoles": colIndex = 3; break;
                    case "Jueves": colIndex = 4; break;
                    case "Viernes": colIndex = 5; break;
                    case "Sábado": colIndex = 6; break;
                }

                if (colIndex > 0)
                {
                    foreach(DataGridViewRow row in dgvHorario.Rows)
                    {
                        var tag = row.Tag as Tuple<TimeSpan, TimeSpan>;
                        if (tag == null) continue;

                        TimeSpan rInicio = tag.Item1;
                        TimeSpan rFin = tag.Item2;

                        if (b.HoraInicio <= rInicio && b.HoraFin >= rFin)
                        {
                            row.Cells[colIndex].Style.BackColor = COLOR_DISPONIBLE;
                        }
                    }
                }
            }
            dgvHorario.ClearSelection();
        }

        public void GuardarDisponibilidad(int cedula)
        {
            _lDisponibilidad.EliminarPorDocente(cedula);

            foreach (DataGridViewRow row in dgvHorario.Rows)
            {
                var tag = row.Tag as Tuple<TimeSpan, TimeSpan>;
                TimeSpan rInicio = tag.Item1;
                TimeSpan rFin = tag.Item2;

                for (int c = 1; c < dgvHorario.Columns.Count; c++)
                {
                    if (row.Cells[c].Style.BackColor == COLOR_DISPONIBLE)
                    {
                        string dia = dgvHorario.Columns[c].HeaderText; 
                        string nombreCol = dgvHorario.Columns[c].Name; 

                        var disp = new DisponibilidadDocente
                        {
                            CedulaDocente = cedula,
                            DiaSemana = nombreCol,
                            HoraInicio = rInicio,
                            HoraFin = rFin
                        };
                        _lDisponibilidad.InsertarDisponibilidad(disp);
                    }
                }
            }
        }

        public void MarcarTodo(bool disponible)
        {
             foreach (DataGridViewRow row in dgvHorario.Rows)
                for (int c = 1; c < dgvHorario.Columns.Count; c++)
                    row.Cells[c].Style.BackColor = disponible ? COLOR_DISPONIBLE : COLOR_NO_DISPONIBLE;
        }
        #endregion
    }
}
