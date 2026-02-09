using Datos;
using Entidades;
using Logica;
using Presentacion.Funciones;
using Presentacion.Utilidades;
using Presentacion.Validaciones;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Presentacion.Views
{
    public partial class AsignarMaterias : UserControl
    {
        #region Atributos
        private bool visible = true;
        private bool oculto = false;
        private List<Asignaturas> asignaturas = new List<Asignaturas>();
        private List<string> cedula = new List<string>();
        private bool asignado = false;
        #endregion

        #region Instancias
        L_Docentes lDocentes = new L_Docentes();
        L_Asignaturas lAsignaturas = new L_Asignaturas();
        Errores errores = new Errores();
        #endregion

        public AsignarMaterias()
        {
            InitializeComponent();
        }


        //Validacion de campos vacios

        #region Error Provider
        private bool ValidarCampos()
        {
            Dictionary<Control, string> campos = new Dictionary<Control, string>
            {
                { CmbSemestre, "Semestre"},
                { CmbDocente, "Docente"},
                { CmbAsignatura, "Asignatura"},
                { CmbSeccion, "Sección"}
            };

            return CamposVacios.Start(campos, ErrValidar);
        }

        #endregion

        #region Boton de Asignar
        private async void BtnAsignar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            LabelStateUtil.SetStatus(LblEstado, "Agregando asignatura...", Color.Black);
            LabelStateUtil.SetVisibilidad(LblEstado, visible);
            BtnAsignar.Enabled = false;

            string nombre = (string)CmbAsignatura.SelectedItem!;
            int ced = Convert.ToInt32(cedula[CmbDocente.SelectedIndex]);
            string seccion = (string)CmbSeccion.SelectedItem!;
            int? idUser = Sesion.Actual.IdUsuario > 0 ? Sesion.Actual.IdUsuario : (int?)null;

            errores = await lAsignaturas.AsignarMateria(nombre, ced, seccion, idUser);

            await Task.Delay(100);
            if (errores.EstadoError)
            {
                LabelStateUtil.SetStatus(LblEstado, "Materia asignada exitosamente", Color.Green);
                asignado = true;
                await Task.Delay(3000);
                LabelStateUtil.SetVisibilidad(LblEstado, oculto);
                BtnAsignar.Enabled = true;
            }
            else if (errores.Mensaje.Contains("clave duplicada"))
            {
                LabelStateUtil.SetStatus(LblEstado, "Registro duplicado", Color.Red);
                LabelStateUtil.SetVisibilidad(LblEstado, visible);
                asignado = true;
                BtnAsignar.Enabled = true;
            }
            else
            {
                MessageBox.Show($"{errores.Mensaje}", "Confirmación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LabelStateUtil.SetVisibilidad(LblEstado, oculto);
                BtnAsignar.Enabled = true;
            }
        }

        #endregion

        #region Load
        private async void AsignarMaterias_Load(object sender, EventArgs e)
        {
            asignaturas = await lAsignaturas.ReadAsignaturas();

            if (Errores.Actual.EstadoError == false)
                MessageBox.Show($"{Errores.Actual.Mensaje}", "Listado de asignaturas", MessageBoxButtons.OK, MessageBoxIcon.Error);

            var docentes = await lDocentes.ReadDocentes();

            await Task.Delay(1000);

            if ((Errores.Actual.EstadoError == true) && (docentes.Count == 0))
                MessageBox.Show($"{Errores.Actual.Mensaje}", "Listado de docentes", MessageBoxButtons.OK, MessageBoxIcon.Information);

            else if (Errores.Actual.EstadoError == false)
                MessageBox.Show($"{Errores.Actual.Mensaje}", "Listado de docentes", MessageBoxButtons.OK, MessageBoxIcon.Error);

            foreach (var d in docentes)
            {
                CmbDocente.Items.Add(d.Nombre + " " + d.Apellido);
                cedula.Add(Convert.ToString(d.Cedula));
            }
        }
        #endregion

        #region Boton para volver

        private void BtnVolver_Click(object sender, EventArgs e)
        {
            Form form = this.FindForm()!;
            if (asignado)
            {
                form.DialogResult = DialogResult.OK;
            }
            form?.Close();
        }

        #endregion

        //Arrastrar formulario

        #region Arrastrar formulario
        private void PnlSuperior_MouseDown(object sender, MouseEventArgs e)
        {
            Form form = this.FindForm()!;
            MoverFormulario.ReleaseCapture();
            MoverFormulario.SendMessage(form.Handle, MoverFormulario.WM_NCLBUTTONDOWN, (IntPtr)MoverFormulario.HT_CAPTION, IntPtr.Zero);
        }

        #endregion

        #region Evento SeleccionItemCmb
        private void CmbSemestre_SelectionChangeCommitted(object sender, EventArgs e)
        {
            CmbAsignatura.Items.Clear();

            foreach (Asignaturas asignatura in asignaturas)
            {
                if (asignatura.Semestre == Convert.ToInt32(CmbSemestre.SelectedItem))
                    CmbAsignatura.Items.Add(asignatura.NombreAsignatura);
            };
        }
        #endregion
    }
}
