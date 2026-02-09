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

namespace Presentacion.Views
{
    public partial class ListadoDeAsignaturas : UserControl
    {
        #region Atributos
        private int n = 0;
        private string asignatura = string.Empty;
        private string nombre = string.Empty;
        private int semestre = 0;
        private string seccion = string.Empty;
        private int i = -1;
        #endregion

        #region Instancias
        L_Asignaturas lAsignaturas = new L_Asignaturas();
        L_Docentes lDocentes = new L_Docentes();
        Errores errores = new Errores();
        #endregion

        public ListadoDeAsignaturas()
        {
            InitializeComponent();
        }

        #region Metodo Recargar DGV
        private async void RecargarDGV()
        {
            DgvAsignaturas.Rows.Clear();

            var docentes = await lDocentes.ReadDocentes();

            var asignaturas = await lAsignaturas.ReadAsignaciones();

            i = -1;
            foreach (var a in asignaturas)
            {
                i++;
                DgvAsignaturas.Rows.Add(
                    a.Semestre,
                    a.Seccion,
                    a.NombreAsignatura
                );
                DgvAsignaturas.Rows[i].Cells[3].Value = "Sin Asignar";
                foreach (var d in docentes)
                {
                    if (a.CedulaAsignada == d.Cedula)
                        DgvAsignaturas.Rows[i].Cells[3].Value = d.Nombre + " " + d.Apellido;
                }
                DgvAsignaturas.Rows[i].Cells[4].Value = !string.IsNullOrEmpty(a.NombreUsuario) ? a.NombreUsuario + " " + a.ApellidoUsuario : "Asignada por Sistema";
            }

            DgvAsignaturas.ClearSelection();
        }
        #endregion

        #region Resize
        private void TlpPrincipal_Resize(object sender, EventArgs e)
        {
            int ancho = ClientSize.Width;
            int alto = ClientSize.Height;

            //alto
            DgvAsignaturas.Height = (int)(alto * 0.60); //60%
            PnlBotones.Height = (int)(alto * 0.40); //40%
            //ancho
            DgvAsignaturas.Width = (int)(ancho); //100%

            //columnas
            ColSemestre.Width = (int)(ancho * 0.15); //15%
            ColSeccion.Width = (int)(ancho * 0.15); //15%
            ColAsignatura.Width = (int)(ancho * 0.25); //25%
            ColDocenteAsignado.Width = (int)(ancho * 0.25); //25%
            ColUsuario.Width = (int)(ancho * 0.20); //20%
        }
        #endregion

        #region Load
        private void ListadoDeAsignaturas_Load(object sender, EventArgs e)
        {
            RecargarDGV();
        }
        #endregion

        #region Click
        private async void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (DgvAsignaturas.SelectedRows.Count == 0)
            {
                MessageBox.Show($"Debe seleccionar una fila", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            errores = await lAsignaturas.DeleteAsignacion(asignatura, seccion);
            if (errores.EstadoError)
            {
                MessageBox.Show($"{errores.Mensaje}", "Confirmación", MessageBoxButtons.OK, MessageBoxIcon.Information);

                RecargarDGV();
            }
            else
            {
                MessageBox.Show($"{errores.Mensaje}", "Confirmación", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            DgvAsignaturas.ClearSelection();
        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (DgvAsignaturas.SelectedRows.Count == 0)
            {
                MessageBox.Show($"Debe seleccionar una fila", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            EdicionDeAsignaturas editar = new EdicionDeAsignaturas();
            editar.semestre = semestre;
            editar.nombre = nombre;
            editar.seccion = seccion;
            editar.asignatura = asignatura;
            editar.ShowDialog();

            RecargarDGV();
        }
        #endregion

        #region CellClick
        private void DgvAsignaturas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            n = e.RowIndex;

            if (n != -1)
            {
                semestre = Convert.ToInt32(DgvAsignaturas.Rows[n].Cells[0].Value);
                seccion = (string)DgvAsignaturas.Rows[n].Cells[1].Value;
                asignatura = (string)DgvAsignaturas.Rows[n].Cells[2].Value;
                nombre = (string)DgvAsignaturas.Rows[n].Cells[3].Value;
            }
        }
        #endregion
    }
}