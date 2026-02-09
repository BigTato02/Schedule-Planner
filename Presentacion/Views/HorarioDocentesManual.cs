using Datos;
using Entidades;
using Logica;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Presentacion.Funciones;

namespace Presentacion.Views
{
    public partial class HorarioDocentesManual : UserControl
    {
        #region Variables y Propiedades
        // Instancias de capas lógicas y datos
        private L_Asignaturas _lAsignaturas = new L_Asignaturas();
        private L_Horarios _lHorarios = new L_Horarios();
        private L_Restricciones _lRestricciones = new L_Restricciones();
        private D_Periodos _dPeriodos = new D_Periodos();
        private L_Disponibilidad _lDisponibilidad = new L_Disponibilidad();

        // Listas en memoria para gestión de datos
        private List<Asignaciones> _listaAsignacionesFull = new List<Asignaciones>();
        private List<Horarios> _listaHorariosFull = new List<Horarios>();
        private List<Periodos> _listaPeriodos = new List<Periodos>();
        private List<Asignaturas> _listaAsignaturasBase = new List<Asignaturas>();

        // Herramientas de exportación y transformación
        private L_ExportarExcel _excel = new L_ExportarExcel();
        private L_ExportarPDF _pdf = new L_ExportarPDF();
        private L_TransformadorHorario _transformador = new L_TransformadorHorario();
        #endregion

        #region Constructor
        // Configuración inicial del control de usuario
        public HorarioDocentesManual()
        {
            InitializeComponent();
            DoubleBuffer.HabilitarOptimizado(this, true);
            ConfigurarGrillaEstilo();

            DgvHorario.CellClick += DgvHorario_CellClick;
            BtnExcel.Click += BtnExcel_Click;
            BtnPDF.Click += BtnPDF_Click;
            BtnAgregar.Click += BtnAgregar_Click;
            BtnEliminar.Click += BtnEliminar_Click;
            BtnFinalizar.Click += BtnFinalizar_Click;

            CmbAsignatura.SelectedIndexChanged += (s, e) =>
            {
                bool hayAsignatura = CmbAsignatura.SelectedItem != null;
                CmbHoraInicio.Enabled = hayAsignatura;
                CmbHoraFin.Enabled = hayAsignatura;
                BtnAgregar.Enabled = hayAsignatura;

                if (!hayAsignatura)
                {
                    CmbHoraInicio.SelectedIndex = -1;
                    CmbHoraFin.SelectedIndex = -1;
                    LblDocenteInfo.Text = "Docente: --";
                    LblDocenteInfo.ForeColor = Color.Blue;
                }
                else
                {
                    ActualizarInfoDocente();
                }
            };
        }
        #endregion

        #region Eventos
        // Manejadores de eventos de UI (Carga, Selección, Botones)

        private async void HorarioDocentesManual_Load(object sender, EventArgs e)
        {
            try
            {
                await _dPeriodos.InicializarPeriodosDefecto();

                _listaAsignacionesFull = await _lAsignaturas.ReadAsignaciones();
                _listaHorariosFull = await _lHorarios.ReadHorarios();
                _listaPeriodos = await _dPeriodos.ReadPeriodos();
                _listaAsignaturasBase = await _lAsignaturas.ReadAsignaturas();

                LlenarBloquesHorarios();

                CmbSemestre.SelectedIndex = -1;
                CmbSeccion.SelectedIndex = -1;
                CmbAsignatura.DataSource = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando datos docentes: " + ex.Message);
            }
        }

        private void CmbSemestre_SelectionChangeCommitted(object sender, EventArgs e)
        {
            CmbSeccion.Enabled = true;
            CmbSeccion.SelectedIndex = -1;
            CmbAsignatura.DataSource = null;
            LblDocenteInfo.Text = "Docente: --";
            FiltrarGrilla();
        }

        private void CmbSeccion_SelectionChangeCommitted(object sender, EventArgs e)
        {
            CmbAsignatura.Enabled = true;
            CargarComboAsignaturas();
            LblDocenteInfo.Text = "Docente: --";
            FiltrarGrilla();
        }

        private async void BtnAgregar_Click(object sender, EventArgs e)
        {
            if (CmbAsignatura.SelectedItem == null || CmbHoraInicio.SelectedIndex == -1 || CmbHoraFin.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione Asignatura, Hora Inicio y Hora Fin.", "Faltan datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (CmbHoraInicio.SelectedIndex > CmbHoraFin.SelectedIndex)
            {
                MessageBox.Show("La Hora Inicio debe ser menor o igual a la Hora Fin.", "Error de rango", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (DgvHorario.CurrentCell == null || DgvHorario.CurrentCell.ColumnIndex <= 0)
            {
                MessageBox.Show("Haga clic en cualquier celda del DÍA deseado (Lunes, Martes, etc.) en la grilla.", "Seleccione Día", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string nombreAsignatura = CmbAsignatura.SelectedValue.ToString();
            string seccion = CmbSeccion.SelectedItem.ToString();
            string semStr = CmbSemestre.SelectedItem.ToString();
            int colIndex = DgvHorario.CurrentCell.ColumnIndex;

            int idAsignacion = 0;
            try
            {
                int? idUser = Sesion.Actual.IdUsuario > 0 ? Sesion.Actual.IdUsuario : (int?)null;
                idAsignacion = await _lAsignaturas.GarantizarAsignacion(nombreAsignatura, seccion, idUser);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error obteniendo asignación: " + ex.Message, "Error BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (idAsignacion == 0)
            {
                MessageBox.Show("No se pudo obtener el ID de asignación (0).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var asignacionEnMemoria = _listaAsignacionesFull.FirstOrDefault(a => a.IdAsignacion == idAsignacion);
            if (asignacionEnMemoria == null)
            {
                asignacionEnMemoria = new Asignaciones
                {
                    IdAsignacion = idAsignacion,
                    NombreAsignatura = nombreAsignatura,
                    Seccion = seccion,
                    Semestre = int.Parse(semStr),
                    Nombre = "",
                    Apellido = "",
                    CedulaAsignada = 0
                };
                _listaAsignacionesFull.Add(asignacionEnMemoria);
            }

            if (asignacionEnMemoria.CedulaAsignada <= 0)
            {
                var resp = MessageBox.Show("⚠ ESTA ASIGNATURA NO TIENE DOCENTE ASIGNADO.\n\nEl sistema no puede validar disponibilidad ni cruces de horarios sin un docente.\nSe agregará solo el nombre de la materia.\n\n¿Desea continuar de todos formas?",
                    "Falta Docente", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (resp == DialogResult.No) return;
            }

            string textoCelda = nombreAsignatura;
            if (asignacionEnMemoria.CedulaAsignada > 0)
            {
                string nombreDocente = $"{asignacionEnMemoria.Nombre} {asignacionEnMemoria.Apellido}".Trim();
                textoCelda += $"\n({nombreDocente})";
            }

            bool algunError = false;
            for (int r = CmbHoraInicio.SelectedIndex; r <= CmbHoraFin.SelectedIndex; r++)
            {
                var periodoTarget = MapearCeldaAPeriodo(r, colIndex);
                if (periodoTarget != null)
                {
                    if (asignacionEnMemoria.CedulaAsignada > 0)
                    {
                        int cedula = asignacionEnMemoria.CedulaAsignada;

                        bool estaDisponible = await _lDisponibilidad.VerificarDisponibilidad(cedula, periodoTarget.IdPeriodo);
                        if (!estaDisponible)
                        {
                            var listaDisp = _lDisponibilidad.GetDisponibilidadPorDocente(cedula);
                            string msgDisp = "El docente NO tiene disponibilidad en este horario.\n\nHorarios Disponibles registrados:\n";

                            if (listaDisp.Count == 0)
                            {
                                msgDisp += "- Ninguno (Sin disponibilidad registrada).";
                            }
                            else
                            {
                                var grupos = listaDisp.OrderBy(d => d.DiaSemana).ThenBy(d => d.HoraInicio);
                                foreach (var d in grupos)
                                {
                                    msgDisp += $"- {d.DiaSemana}: {d.HoraInicio:hh\\:mm} - {d.HoraFin:hh\\:mm}\n";
                                }
                            }

                            MessageBox.Show($"{msgDisp}\n\nIntenta agendar en uno de los bloques listados.", "Fuera de Disponibilidad", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            algunError = true;
                            continue;
                        }

                        bool cruce = await _lHorarios.VerificarCruceDocente(cedula, periodoTarget.IdPeriodo);
                        if (cruce)
                        {
                            MessageBox.Show($"El docente {asignacionEnMemoria.Nombre} {asignacionEnMemoria.Apellido} ya tiene clase asignada en otra sección en el horario {periodoTarget.HoraInicio} - {periodoTarget.HoraFin}.", "Cruce de Horario", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            algunError = true;
                            continue;
                        }
                    }

                    Horarios nuevo = new Horarios { IdAsignacion = idAsignacion, IdPeriodo = periodoTarget.IdPeriodo };
                    var res = await _lHorarios.InsertarHorarioManual(nuevo);

                    if (res.Exito)
                    {
                        nuevo.IdHorario = res.IdGenerado;
                        DgvHorario.Rows[r].Cells[colIndex].Value = textoCelda;
                        DgvHorario.Rows[r].Cells[colIndex].Style.BackColor = Color.LightGreen;
                        _listaHorariosFull.Add(nuevo);
                    }
                    else
                    {
                        algunError = true;
                    }
                }
            }

            if (algunError)
                MessageBox.Show("El proceso finalizó con algunas advertencias o bloques no asignados.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private async void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (CmbSemestre.SelectedItem == null || CmbSeccion.SelectedItem == null)
            {
                MessageBox.Show("Seleccione Semestre y Sección para gestionar la eliminación.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool celdaConData = false;
            string valorCelda = "";
            int r = -1, c = -1;

            if (DgvHorario.CurrentCell != null && DgvHorario.CurrentCell.ColumnIndex > 0)
            {
                r = DgvHorario.CurrentCell.RowIndex;
                c = DgvHorario.CurrentCell.ColumnIndex;
                var val = DgvHorario.Rows[r].Cells[c].Value;
                if (val != null && !string.IsNullOrWhiteSpace(val.ToString()))
                {
                    celdaConData = true;
                    valorCelda = val.ToString();
                }
            }

            if (celdaConData)
            {
                string nombreAsig = valorCelda.Split('\n')[0].Trim();

                var resp = MessageBox.Show($"¿Qué desea eliminar?\n\n[SÍ] -> Eliminar solo '{nombreAsig}' de la celda seleccionada.\n[NO] -> Eliminar TODO el horario de la sección.\n[CANCELAR] -> No hacer nada.",
                    "Opciones de Eliminación", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

                if (resp == DialogResult.Yes)
                {
                    await EliminarUno(r, c, nombreAsig);
                }
                else if (resp == DialogResult.No)
                {
                    await EliminarTodo();
                }
            }
            else
            {
                if (MessageBox.Show("¿Desea limpiar TODO el horario de esta sección?", "Limpiar Horario", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    await EliminarTodo();
                }
            }
        }

        private void BtnFinalizar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Horario Docente completado.\nSe han verificado cruces y disponibilidades.", "Finalizado", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnExcel_Click(object sender, EventArgs e) => Exportar(true);

        private void BtnPDF_Click(object sender, EventArgs e) => Exportar(false);

        private void DgvHorario_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex <= 0) return;
            if (CmbHoraInicio.Items.Count > e.RowIndex)
            {
                CmbHoraInicio.SelectedIndex = e.RowIndex;
                CmbHoraFin.SelectedIndex = e.RowIndex;
            }
        }
        #endregion

        #region Métodos Privados
        // Lógica de negocio, validaciones y funciones auxiliares

        private void ActualizarInfoDocente()
        {
            if (CmbAsignatura.SelectedValue == null || CmbSeccion.SelectedItem == null) return;

            string nombreAsig = CmbAsignatura.SelectedValue.ToString();
            string seccion = CmbSeccion.SelectedItem.ToString();

            var asignacion = _listaAsignacionesFull.FirstOrDefault(a =>
                a.NombreAsignatura == nombreAsig && a.Seccion == seccion);

            if (asignacion != null && asignacion.CedulaAsignada > 0)
            {
                LblDocenteInfo.Text = $"Docente: {asignacion.Nombre} {asignacion.Apellido} (Cédula: {asignacion.CedulaAsignada})";
                LblDocenteInfo.ForeColor = Color.DarkGreen;
            }
            else
            {
                LblDocenteInfo.Text = "Docente: NO ASIGNADO (Sin profesor en BD)";
                LblDocenteInfo.ForeColor = Color.Red;
            }
        }

        private void ConfigurarGrillaEstilo()
        {
            DgvHorario.AutoGenerateColumns = false;
            DgvHorario.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            DgvHorario.GridColor = Color.Black;
            DgvHorario.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        }

        private void LlenarBloquesHorarios()
        {
            var bloques = _listaPeriodos
                .Select(p => new { p.HoraInicio, p.HoraFin })
                .Distinct()
                .OrderBy(p => p.HoraInicio)
                .Select(p => $"{p.HoraInicio:h\\:mm} - {p.HoraFin:h\\:mm}")
                .ToList();

            DgvHorario.Rows.Clear();
            foreach (var b in bloques)
            {
                DgvHorario.Rows.Add(b, "", "", "", "", "", "");
            }

            CmbHoraInicio.DataSource = new List<string>(bloques);
            CmbHoraFin.DataSource = new List<string>(bloques);
            CmbHoraInicio.SelectedIndex = -1;
            CmbHoraFin.SelectedIndex = -1;

            AjustarAlturaDataGridView(DgvHorario);
        }

        private void CargarComboAsignaturas()
        {
            if (CmbSemestre.SelectedItem == null) return;

            string semStr = CmbSemestre.SelectedItem.ToString();
            int sem = int.Parse(semStr);

            var asignaturasDelSemestre = _listaAsignaturasBase
                .Where(a => a.Semestre == sem)
                .ToList();

            CmbAsignatura.DataSource = asignaturasDelSemestre;
            CmbAsignatura.DisplayMember = "NombreAsignatura";
            CmbAsignatura.ValueMember = "NombreAsignatura";
            CmbAsignatura.SelectedIndex = -1;
        }

        private async Task EliminarUno(int r, int c, string nombreAsig)
        {
            var periodoTarget = MapearCeldaAPeriodo(r, c);
            if (periodoTarget == null) return;

            string seccion = CmbSeccion.SelectedItem.ToString();
            var asignacion = _listaAsignacionesFull.FirstOrDefault(a =>
                a.NombreAsignatura.Trim().Equals(nombreAsig, StringComparison.OrdinalIgnoreCase) &&
                a.Seccion == seccion);

            if (asignacion == null)
            {
                DgvHorario.Rows[r].Cells[c].Value = "";
                DgvHorario.Rows[r].Cells[c].Style.BackColor = Color.White;
                return;
            }

            var horarioToDelete = _listaHorariosFull.FirstOrDefault(h => h.IdAsignacion == asignacion.IdAsignacion && h.IdPeriodo == periodoTarget.IdPeriodo);

            if (horarioToDelete != null)
            {
                bool deleted = await _lHorarios.EliminarHorario(horarioToDelete.IdHorario);
                if (deleted)
                {
                    DgvHorario.Rows[r].Cells[c].Value = "";
                    DgvHorario.Rows[r].Cells[c].Style.BackColor = Color.White;
                    _listaHorariosFull.Remove(horarioToDelete);
                }
            }
            else
            {
                DgvHorario.Rows[r].Cells[c].Value = "";
                DgvHorario.Rows[r].Cells[c].Style.BackColor = Color.White;
            }
        }

        private async Task EliminarTodo()
        {
            string sem = CmbSemestre.SelectedItem.ToString();
            string sec = CmbSeccion.SelectedItem.ToString();

            var horariosToDelete = _listaHorariosFull
                .Join(_listaAsignacionesFull, h => h.IdAsignacion, a => a.IdAsignacion, (h, a) => new { h, a })
                .Where(x => x.a.Semestre.ToString() == sem && x.a.Seccion == sec)
                .Select(x => x.h)
                .ToList();

            if (horariosToDelete.Count == 0)
            {
                MessageBox.Show("No hay horarios para eliminar.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            foreach (var h in horariosToDelete)
            {
                bool deleted = await _lHorarios.EliminarHorario(h.IdHorario);
                if (deleted) _listaHorariosFull.Remove(h);
            }

            MessageBox.Show("Horario limpiado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            FiltrarGrilla();
        }

        private void Exportar(bool esExcel)
        {
            if (CmbSemestre.SelectedItem == null || CmbSeccion.SelectedItem == null)
            {
                MessageBox.Show("Seleccione Semestre y Sección.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string sem = CmbSemestre.SelectedItem.ToString();
            string sec = CmbSeccion.SelectedItem.ToString();

            var datosFiltrados = _listaHorariosFull
                .Join(_listaAsignacionesFull, h => h.IdAsignacion, a => a.IdAsignacion, (h, a) => new { h, a })
                .Where(x => x.a.Semestre.ToString() == sem && x.a.Seccion == sec)
                .Select(x => new Horarios
                {
                    IdHorario = x.h.IdHorario,
                    IdAsignacion = x.h.IdAsignacion,
                    IdPeriodo = x.h.IdPeriodo,
                    DiaSemana = _listaPeriodos.FirstOrDefault(p => p.IdPeriodo == x.h.IdPeriodo)?.DiaSemana ?? "",
                    HoraInicio = _listaPeriodos.FirstOrDefault(p => p.IdPeriodo == x.h.IdPeriodo)?.HoraInicio ?? TimeSpan.Zero,
                    HoraFin = _listaPeriodos.FirstOrDefault(p => p.IdPeriodo == x.h.IdPeriodo)?.HoraFin ?? TimeSpan.Zero,
                    NombreAsignatura = x.a.NombreAsignatura,
                    NombreDocente = (x.a.CedulaAsignada > 0) ? $"{x.a.Nombre} {x.a.Apellido}" : ""
                })
                .ToList();

            if (datosFiltrados.Count == 0) return;

            var datosGrilla = _transformador.ConvertirAGrilla(datosFiltrados);

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.FileName = $"Horario_Docente_Sem{sem}_Sec{sec}_{DateTime.Now:yyyyMMdd}";
            sfd.Filter = esExcel ? "Excel Files|*.xlsx" : "PDF Files|*.pdf";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    this.Cursor = Cursors.WaitCursor;
                    string titulo = $"HORARIO DOCENTE SEMESTRE {sem} - SECCIÓN {sec}";

                    string hexColor = "#008080";

                    if (esExcel) _excel.ExportarHorario(datosGrilla, sfd.FileName, titulo, hexColor);
                    else _pdf.ExportarHorario(datosGrilla, sfd.FileName, titulo, hexColor);

                    this.Cursor = Cursors.Default;
                    var resp = MessageBox.Show("Exportación exitosa. ¿Abrir?", "Éxito", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (resp == DialogResult.Yes)
                    {
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = sfd.FileName, UseShellExecute = true });
                    }
                }
                catch (Exception ex)
                {
                    this.Cursor = Cursors.Default;
                    MessageBox.Show("Error exportando: " + ex.Message);
                }
            }
        }

        private Periodos MapearCeldaAPeriodo(int rowIndex, int colIndex)
        {
            if (_listaPeriodos.Count == 0) return null;
            string dia = "";
            switch (colIndex)
            {
                case 1: dia = "LUNES"; break;
                case 2: dia = "MARTES"; break;
                case 3: dia = "MIERCOLES"; break;
                case 4: dia = "JUEVES"; break;
                case 5: dia = "VIERNES"; break;
                case 6: dia = "SABADO"; break;
            }
            string label = DgvHorario.Rows[rowIndex].Cells[0].Value.ToString();
            string horaInicioStr = label.Split('-')[0].Trim();
            TimeSpan tsInicio;
            if (!TimeSpan.TryParse(horaInicioStr, out tsInicio)) return null;

            return _listaPeriodos.FirstOrDefault(p =>
               (p.DiaSemana.Trim().ToUpper() == dia || (dia == "MIERCOLES" && p.DiaSemana.ToUpper().Contains("MIÉR"))) &&
               p.HoraInicio == tsInicio
           );
        }

        private async void FiltrarGrilla()
        {
            for (int r = 0; r < DgvHorario.Rows.Count; r++)
                for (int c = 1; c < DgvHorario.Columns.Count; c++)
                {
                    DgvHorario.Rows[r].Cells[c].Value = "";
                    DgvHorario.Rows[r].Cells[c].Style.BackColor = Color.White;
                }

            if (CmbSemestre.SelectedItem == null || CmbSeccion.SelectedItem == null) return;
            string sem = CmbSemestre.SelectedItem.ToString();
            string sec = CmbSeccion.SelectedItem.ToString();

            var filtrados = _listaHorariosFull
                .Join(_listaAsignacionesFull, h => h.IdAsignacion, a => a.IdAsignacion, (h, a) => new { h, a })
                .Where(x => x.a.Semestre.ToString() == sem && x.a.Seccion == sec)
                .ToList();

            foreach (var item in filtrados)
            {
                var per = _listaPeriodos.FirstOrDefault(p => p.IdPeriodo == item.h.IdPeriodo);
                if (per != null)
                {
                    string texto = item.a.NombreAsignatura;
                    Color colorFondo = Color.LightBlue;
                    if (item.a.CedulaAsignada > 0)
                    {
                        texto += $"\n({item.a.Nombre} {item.a.Apellido})";

                        bool disponible = await _lDisponibilidad.VerificarDisponibilidad(item.a.CedulaAsignada, item.h.IdPeriodo);
                        if (!disponible)
                        {
                            colorFondo = Color.LightCoral;
                            texto += "\n(NO DISPONIBLE)";
                        }
                    }

                    PintarCelda(per, texto, colorFondo);
                }
            }
        }

        private void PintarCelda(Periodos per, string texto, Color color)
        {
            int colIndex = -1;
            switch (per.DiaSemana.ToUpper())
            {
                case "LUNES": colIndex = 1; break;
                case "MARTES": colIndex = 2; break;
                case "MIERCOLES": case "MIÉRCOLES": colIndex = 3; break;
                case "JUEVES": colIndex = 4; break;
                case "VIERNES": colIndex = 5; break;
                case "SABADO": case "SÁBADO": colIndex = 6; break;
            }
            if (colIndex == -1) return;

            string horaInicioStr = per.HoraInicio.ToString(@"h\:mm");
            for (int r = 0; r < DgvHorario.Rows.Count; r++)
            {
                if (DgvHorario.Rows[r].Cells[0].Value.ToString().StartsWith(horaInicioStr))
                {
                    DgvHorario.Rows[r].Cells[colIndex].Value = texto;
                    DgvHorario.Rows[r].Cells[colIndex].Style.BackColor = color;
                    break;
                }
            }
        }

        private void AjustarAlturaDataGridView(DataGridView dgv)
        {
            int altura = dgv.ColumnHeadersHeight;

            foreach (DataGridViewRow fila in dgv.Rows)
            {
                if (!fila.IsNewRow)
                    altura += fila.Height;
            }

            dgv.Height = altura;
        }

        #endregion
    }
}
