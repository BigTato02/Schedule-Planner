using Logica;
using Entidades;
using Datos;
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
    public partial class HorarioAsignaturasAutomatico : UserControl
    {
        #region Variables y Propiedades
        // Referencias a lógica, datos y listas en memoria
        private L_GeneradorHorarios _generador = new L_GeneradorHorarios();
        private L_Horarios _lHorarios = new L_Horarios();
        private L_Asignaturas _lAsignaturas = new L_Asignaturas();
        private D_Periodos _dPeriodos = new D_Periodos();

        private List<Horarios> _horariosGenerados = new List<Horarios>();
        private List<Asignaciones> _asignaciones = new List<Asignaciones>();
        private List<Periodos> _listaPeriodos = new List<Periodos>();

        private L_ExportarExcel _excel = new L_ExportarExcel();
        private L_ExportarPDF _pdf = new L_ExportarPDF();
        private L_TransformadorHorario _transformador = new L_TransformadorHorario();
        #endregion

        #region Constructor
        // Configuración inicial del formulario
        public HorarioAsignaturasAutomatico()
        {
            InitializeComponent();
            DoubleBuffer.HabilitarOptimizado(this, true);
            ConfigurarGrilla();

            BtnEliminar.Visible = false;

            BtnExcel.Click += BtnExcel_Click;
            BtnPDF.Click += BtnPDF_Click;

            ChkRespetarDocentes.CheckedChanged += (s, e) => FiltrarGrilla();

            this.Load += HorarioAsignaturasAutomatico_Load;
            CmbSemestre.SelectedIndexChanged += (s, e) => FiltrarGrilla();
            CmbSeccion.SelectedIndexChanged += (s, e) => FiltrarGrilla();
        }
        #endregion

        #region Eventos
        // Manejo de interacciones de usuario (Carga, Botones)

        private async void HorarioAsignaturasAutomatico_Load(object sender, EventArgs e)
        {
            await CargarHorariosEnGrilla();
        }

        private void BtnExcel_Click(object sender, EventArgs e)
        {
            Exportar(true);
        }

        private void BtnPDF_Click(object sender, EventArgs e)
        {
            Exportar(false);
        }

        private async void BtnGenerar_Click(object sender, EventArgs e)
        {
            if (CmbSemestre.SelectedItem == null || CmbSeccion.SelectedItem == null)
            {
                MessageBox.Show("Debe seleccionar Semestre y Sección para generar el horario.", "Faltan Datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int semestre = int.Parse(CmbSemestre.SelectedItem.ToString());
            string seccion = CmbSeccion.SelectedItem.ToString();

            bool respetarDocentes = ChkRespetarDocentes.Checked;
            bool ignorarDocentes = !respetarDocentes;

            string modoMsg = respetarDocentes ? "MODO DOCENTES (Se respetan restricciones)" : "MODO ASIGNATURAS (Propuesta rápida)";
            string confirmMsg = $"¿Está seguro de generar el horario para SEMESTRE {semestre} - SECCIÓN {seccion}?\n\n" +
                                $"Se borrarán solo los horarios previos de esta sección.\n\n{modoMsg}";

            var confirm = MessageBox.Show(confirmMsg, "Confirmar Generación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                this.Cursor = Cursors.WaitCursor;
                BtnGenerar.Enabled = false;

                string validacion = await _generador.ValidarConfiguracionPrevia();
                if (validacion != "OK")
                {
                    MessageBox.Show(validacion, "Falta Configuración", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var resultado = await _generador.GenerarHorarioAutomatico(semestre, seccion, ignorarDocentes);

                if (resultado.EstadoError)
                {
                    MessageBox.Show(resultado.Mensaje, "Generación Completada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await CargarHorariosEnGrilla();
                }
                else
                {
                    MessageBox.Show(resultado.Mensaje, "Error en Generación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error crítico: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
                BtnGenerar.Enabled = true;
            }
        }
        #endregion

        #region Métodos Privados
        // Lógica de exportación, configuración y filtrado de grilla

        private void Exportar(bool esExcel)
        {
            string semestreStr = CmbSemestre.SelectedItem?.ToString();
            string seccionActual = CmbSeccion.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(semestreStr) || string.IsNullOrEmpty(seccionActual))
            {
                MessageBox.Show("Seleccione Semestre y Sección para exportar.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var resp = MessageBox.Show($"¿Desea exportar los horarios de TODO el Semestre {semestreStr}?\n\n[SÍ] -> Generar un solo archivo con todas las secciones (A, B, C...).\n[NO] -> Exportar solo la Sección {seccionActual} actual.",
                "Tipo de Exportación", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

            if (resp == DialogResult.Cancel) return;

            bool modoMasivo = (resp == DialogResult.Yes);

            SaveFileDialog sfd = new SaveFileDialog();
            string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmm");

            if (modoMasivo)
                sfd.FileName = $"Horarios_Semestre_{semestreStr}_Completo_{timestamp}";
            else
                sfd.FileName = $"Horario_Sem{semestreStr}_Sec{seccionActual}_{timestamp}";

            sfd.Filter = esExcel ? "Excel Files|*.xlsx" : "PDF Files|*.pdf";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    this.Cursor = Cursors.WaitCursor;

                    if (modoMasivo)
                    {

                        int semInt = int.Parse(semestreStr);


                        var seccionesDelSemestre = _asignaciones
                            .Where(a => a.Semestre == semInt)
                            .Select(a => a.Seccion)
                            .Distinct()
                            .OrderBy(s => s)
                            .ToList();

                        if (seccionesDelSemestre.Count == 0) throw new Exception("No hay secciones registradas para este semestre.");

                        var datosMasivos = new Dictionary<string, List<FilaHorarioGrilla>>();

                        foreach (var sec in seccionesDelSemestre)
                        {
                            var horariosSec = _horariosGenerados
                                .Join(_asignaciones, h => h.IdAsignacion, a => a.IdAsignacion, (h, a) => new { h, a })
                                .Where(x => x.a.Semestre == semInt && x.a.Seccion == sec)
                                .Select(x => x.h)
                                .ToList();

                            if (horariosSec.Count > 0)
                            {
                                var grilla = _transformador.ConvertirAGrilla(horariosSec);
                                datosMasivos.Add(sec, grilla);
                            }
                        }

                        if (datosMasivos.Count == 0) throw new Exception("No hay horarios generados para ninguna sección de este semestre.");

                        string titulo = $"HORARIOS SEMESTRE {semestreStr}";
                        string[] colores = { "#663399", "#2E8B57", "#4682B4", "#B22222", "#D2691E", "#008B8B" };

                        if (esExcel) _excel.ExportarHorariosMasivos(datosMasivos, sfd.FileName, titulo, colores);
                        else _pdf.ExportarHorariosMasivos(datosMasivos, sfd.FileName, titulo, colores);
                    }
                    else
                    {

                        var datosFiltrados = _horariosGenerados
                            .Join(_asignaciones, h => h.IdAsignacion, a => a.IdAsignacion, (h, a) => new { h, a })
                            .Where(x => x.a.Semestre.ToString() == semestreStr && x.a.Seccion == seccionActual)
                            .Select(x => x.h)
                            .ToList();

                        if (datosFiltrados.Count == 0) throw new Exception("No se encontraron horarios generados para esta sección.");

                        var datosGrilla = _transformador.ConvertirAGrilla(datosFiltrados);
                        string titulo = $"HORARIO SEMESTRE {semestreStr} - SECCIÓN {seccionActual}";


                        string hexColor = "#663399";

                        using (ColorDialog cd = new ColorDialog())
                        {
                            cd.AllowFullOpen = true;
                            cd.Color = Color.FromArgb(102, 51, 153);
                            if (cd.ShowDialog() == DialogResult.OK)
                                hexColor = $"#{cd.Color.R:X2}{cd.Color.G:X2}{cd.Color.B:X2}";
                        }

                        if (esExcel) _excel.ExportarHorario(datosGrilla, sfd.FileName, titulo, hexColor);
                        else _pdf.ExportarHorario(datosGrilla, sfd.FileName, titulo, hexColor);
                    }

                    this.Cursor = Cursors.Default;
                    var respOpen = MessageBox.Show("Exportación exitosa.\n¿Desea abrir el archivo?", "Éxito", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (respOpen == DialogResult.Yes)
                    {
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                        {
                            FileName = sfd.FileName,
                            UseShellExecute = true
                        });
                    }
                }
                catch (Exception ex)
                {
                    this.Cursor = Cursors.Default;
                    MessageBox.Show("Error exportando: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ConfigurarGrilla()
        {
            DgvHorario.AutoGenerateColumns = false;
            DgvHorario.Rows.Clear();
            TimeSpan horaActual = new TimeSpan(7, 0, 0);
            for (int i = 0; i < 14; i++)
            {
                TimeSpan finBloque = horaActual.Add(new TimeSpan(0, 45, 0));
                string etiqueta = $"{horaActual:hh\\:mm} - {finBloque:hh\\:mm}";

                DgvHorario.Rows.Add(etiqueta, "", "", "", "", "", "");

                horaActual = finBloque;
            }
        }

        private async Task CargarHorariosEnGrilla()
        {
            _asignaciones = await _lAsignaturas.ReadAsignaciones();
            _horariosGenerados = await _lHorarios.ReadHorarios();
            _listaPeriodos = await _dPeriodos.ReadPeriodos();

            FiltrarGrilla();
        }

        private void FiltrarGrilla()
        {
            if (DgvHorario.Rows.Count == 0 || _listaPeriodos.Count == 0) return;

            for (int r = 0; r < DgvHorario.Rows.Count; r++)
                for (int c = 1; c < DgvHorario.Columns.Count; c++)
                {
                    DgvHorario.Rows[r].Cells[c].Value = "";
                    DgvHorario.Rows[r].Cells[c].Style.BackColor = Color.White;
                }

            string semestre = CmbSemestre.SelectedItem?.ToString();
            string seccion = CmbSeccion.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(semestre) || string.IsNullOrEmpty(seccion)) return;

            var horariosFiltrados = _horariosGenerados
                .Join(_asignaciones, h => h.IdAsignacion, a => a.IdAsignacion, (h, a) => new { h, a })
                .Where(x => x.a.Semestre.ToString() == semestre && x.a.Seccion == seccion)
                .ToList();

            foreach (var item in horariosFiltrados)
            {
                var per = _listaPeriodos.FirstOrDefault(p => p.IdPeriodo == item.h.IdPeriodo);
                if (per != null)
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

                    int rowIndex = -1;
                    string horaInicioStr = per.HoraInicio.ToString(@"hh\:mm");

                    for (int r = 0; r < DgvHorario.Rows.Count; r++)
                    {
                        string label = DgvHorario.Rows[r].Cells[0].Value.ToString();
                        if (label.StartsWith(horaInicioStr))
                        {
                            rowIndex = r;
                            break;
                        }
                    }

                    if (colIndex != -1 && rowIndex != -1)
                    {
                        string cellText = item.a.NombreAsignatura;

                        if (ChkRespetarDocentes.Checked && item.a.CedulaAsignada > 0)
                        {
                            cellText += $"\n({item.a.Nombre} {item.a.Apellido})";
                        }

                        DgvHorario.Rows[rowIndex].Cells[colIndex].Value = cellText;
                        DgvHorario.Rows[rowIndex].Cells[colIndex].Style.BackColor = Color.LightBlue;
                    }
                }
            }
        }
        #endregion
    }
}