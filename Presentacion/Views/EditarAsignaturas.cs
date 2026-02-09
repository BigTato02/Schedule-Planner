using Datos;
using Entidades;
using Logica;
using Presentacion.Funciones;
using Presentacion.Utilidades;
using Presentacion.Validaciones;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presentacion.Views
{
    public partial class EditarAsignaturas : UserControl
    {
        #region Atributos
        public string NombreActual = string.Empty;
        public int Semestre = 0;
        public string Seccion = string.Empty;
        public string Asignatura = string.Empty;
        private bool visible = true;
        private bool oculto = false;
        private List<int> cedula = new List<int>();
        #endregion

        #region Instancias
        private readonly L_Asignaturas lAsignaturas = new L_Asignaturas();
        private readonly L_Docentes lDocentes = new L_Docentes();
        private Errores errores = new Errores();
        #endregion

        public EditarAsignaturas()
        {
            InitializeComponent();
        }

        //Eventos

        #region MouseDown
        private void PnlSuperior_MouseDown(object sender, MouseEventArgs e)
        {
            Form form = this.FindForm()!;
            MoverFormulario.ReleaseCapture();
            MoverFormulario.SendMessage(form.Handle, MoverFormulario.WM_NCLBUTTONDOWN, (IntPtr)MoverFormulario.HT_CAPTION, IntPtr.Zero);
        }
        #endregion

        #region Load
        private async void EditarAsignaturas_Load(object sender, EventArgs e)
        {
            var docentes = await lDocentes.ReadDocentes();

            foreach (var d in docentes)
            {
                CmbDocente.Items.Add(d.Nombre + " " + d.Apellido);
                cedula.Add(d.Cedula);
            }

            TxtSemestre.Text = Convert.ToString(Semestre);
            TxtAsignatura.Text = Asignatura;
            CmbDocente.Text = NombreActual;
            TxtSeccion.Text = Seccion;
        }
        #endregion

        //Botones

        #region Boton para confirmar la edicion

        private async void BtnConfirmar_Click(object sender, EventArgs e)
        {
            //Validar campos vacios

            if (!ValidarCampos())
                return;

            LabelStateUtil.SetStatus(LblEstado, "Editando datos de asignatura...", Color.Black);
            LabelStateUtil.SetVisibilidad(LblEstado, visible);
            BtnConfirmar.Enabled = false;

            Asignaturas asignatura = new Asignaturas()
            {
                NombreAsignatura = TxtAsignatura.Text,
                CedulaAsignada = cedula[CmbDocente.SelectedIndex],
                Seccion = TxtSeccion.Text,
                IdUsuario = Sesion.Actual.IdUsuario > 0 ? Sesion.Actual.IdUsuario : (int?)null
            };

            errores = await lAsignaturas.UpdateAsignacion(asignatura);
            await Task.Delay(100);
            if (errores.EstadoError)
            {
                LabelStateUtil.SetStatus(LblEstado, "Datos de asignatura actualizados exitosamente", Color.Green);
                await Task.Delay(3000);
                LabelStateUtil.SetVisibilidad(LblEstado, oculto);

                this.FindForm()!.Close();
            }
            else if (errores.Mensaje.Contains("registrado"))
            {
                LabelStateUtil.SetStatus(LblEstado, errores.Mensaje, Color.Red);
                LabelStateUtil.SetVisibilidad(LblEstado, oculto);
                BtnConfirmar.Enabled = true;
            }
            else
            {
                MessageBox.Show($"{errores.Mensaje}", "Confirmación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                BtnConfirmar.Enabled = true;
            }
        }

        #endregion


        #region BtnParaVolver
        private void BtnParaVolver_Click(object sender, EventArgs e)
        {
            this.FindForm()!.Close();
        }
        #endregion


        //Validacion de campos vacios

        #region Error Provider
        private bool ValidarCampos()
        {
            Dictionary<Control, string> campos = new Dictionary<Control, string>
            {
                { CmbDocente, "Docente"},
            };

            return CamposVacios.Start(campos, ErrValidar);
        }

        #endregion
    }
}