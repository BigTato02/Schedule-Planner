using Datos;
using Entidades;
using Logica;
using Microsoft.IdentityModel.Tokens;
using Presentacion.Utilidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Presentacion.Views
{
    public partial class ListadoDeDocentes : UserControl
    {
        #region Atributos
        private int n = 0;
        private int cedula = 0;
        private string nombre = string.Empty;
        private string apellido = string.Empty;
        private int i = 0;
        #endregion

        #region Instancias
        L_Docentes lDocentes = new L_Docentes();
        L_Asignaturas lAsignaturas = new L_Asignaturas();
        Errores errores = new Errores();
        #endregion

        public ListadoDeDocentes()
        {
            InitializeComponent();
        }

        #region Metodo Leer Datos BD
        
        private async Task LeerMostrarDatos()
        {
            var docentes = await lDocentes.ReadDocentes();

            var asignaturas = await lAsignaturas.ReadAsignaciones();

            i = -1;
            foreach (var d in docentes)
            {
                i++;
                DgvDocentes.Rows.Add(
                    d.Cedula,
                    d.Nombre,
                    d.Apellido
                );
                foreach (var a in asignaturas)
                {
                    if (a.CedulaAsignada == d.Cedula)
                        if (string.IsNullOrEmpty(Convert.ToString(DgvDocentes.Rows[i].Cells[3].Value))) 
                            DgvDocentes.Rows[i].Cells[3].Value = a.NombreAsignatura;
                        else
                            DgvDocentes.Rows[i].Cells[3].Value += ", " + a.NombreAsignatura;
                }
            }
            DgvDocentes.ClearSelection();
        }
        #endregion

        #region Load
        private async void ListadoDeDocentes_Load(object sender, EventArgs e)
        {
            await LeerMostrarDatos();
        }
        #endregion

        #region Click
        private async void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (DgvDocentes.SelectedRows.Count == 0)
            {
                MessageBox.Show($"Debe seleccionar una fila", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            errores = await lDocentes.DeleteDocente(cedula);
            if (errores.EstadoError)
            {
                MessageBox.Show($"{errores.Mensaje}", "Confirmación", MessageBoxButtons.OK, MessageBoxIcon.Information);

                DgvDocentes.Rows.Clear();

                await LeerMostrarDatos();
            }
            else
            {
                MessageBox.Show($"{errores.Mensaje}", "Confirmación", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            DgvDocentes.ClearSelection();
        }

        private async void BtnEditar_Click(object sender, EventArgs e)
        {
            if (DgvDocentes.SelectedRows.Count == 0)
            {
                MessageBox.Show($"Debe seleccionar una fila", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            EdicionDeDocentes editar = new EdicionDeDocentes();
            editar.cedula = cedula;
            editar.nombre = nombre;
            editar.apellido = apellido;
            editar.ShowDialog();

            DgvDocentes.Rows.Clear();
            await LeerMostrarDatos();
        }
        #endregion

        #region CellClick
        private void DgvDocentes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            n = e.RowIndex;

            if (n != -1)
            {
                cedula = Convert.ToInt32(DgvDocentes.Rows[n].Cells[0].Value);
                nombre = (string)DgvDocentes.Rows[n].Cells[1].Value;
                apellido = (string)DgvDocentes.Rows[n].Cells[2].Value;
            }
        }
        #endregion

    }
}
