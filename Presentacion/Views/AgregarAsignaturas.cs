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

namespace Presentacion.Views
{
    public partial class AgregarAsignaturas : UserControl
    {
        #region Atributos
        private bool visible = true;
        private bool oculto = false;
        private bool agregado = false;
        #endregion

        #region Instancias
        L_Asignaturas lAsignaturas = new L_Asignaturas();
        Errores errores = new Errores();
        #endregion

        public AgregarAsignaturas()
        {
            InitializeComponent();
        }

        //Evento

        #region Click
        private async void BtnAgregarAsignatura_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            LabelStateUtil.SetStatus(LblEstado, "Agregando asignatura...", Color.Black);
            LabelStateUtil.SetVisibilidad(LblEstado, visible);
            BtnAgregarAsignatura.Enabled = false;

            Asignaturas asignatura = new Asignaturas()
            {
                NombreAsignatura = TxtAsignatura.Text,
                Semestre = Convert.ToInt32(CmbSemestre.Text),
                Seccion = CmbSeccion.Text
            };

            errores = await lAsignaturas.AgregarAsignatura(asignatura);
            await Task.Delay(100);

            if (errores.EstadoError)
            {
                LabelStateUtil.SetStatus(LblEstado, errores.Mensaje, Color.Green);
                agregado = true;
                await Task.Delay(1500);
                LabelStateUtil.SetVisibilidad(LblEstado, oculto);
                TxtAsignatura.Clear();
                CmbSemestre.SelectedIndex = -1;
                CmbSeccion.SelectedIndex = -1;
                BtnAgregarAsignatura.Enabled = true;
            }
            else if (errores.Mensaje.Contains("registrado"))
            {
                LabelStateUtil.SetStatus(LblEstado, errores.Mensaje, Color.Red);
                BtnAgregarAsignatura.Enabled = true;
            }
            else
            {
                MessageBox.Show($"{errores.Mensaje}", "Agregar Asignatura", MessageBoxButtons.OK, MessageBoxIcon.Error);
                BtnAgregarAsignatura.Enabled = true;
            }
        }
        #endregion


        //Error

        #region Error Provider

        private bool ValidarCampos()
        {
            Dictionary<Control, string> campos = new Dictionary<Control, string>
              {
                  { CmbSemestre, "Semestre"},
                  { TxtAsignatura, "Asignatura"},
              { CmbSeccion, "Sección"}

              };

            return CamposVacios.Start(campos, ErrValidar);
        }




        #endregion

        //Boton

        #region Boton para volver

        private void BtnVolver_Click(object sender, EventArgs e)
        {
            Form form = this.FindForm()!;
            if (agregado)
            {
                form.DialogResult = DialogResult.OK;
            }
            form?.Close();
        }

        #endregion

        //Arrastrar Formulario

        #region Arrastrar formulario
        private void PnlSuperior_MouseDown(object sender, MouseEventArgs e)
        {
            Form form = this.FindForm()!;
            MoverFormulario.ReleaseCapture();
            MoverFormulario.SendMessage(form.Handle, MoverFormulario.WM_NCLBUTTONDOWN, (IntPtr)MoverFormulario.HT_CAPTION, IntPtr.Zero);
        }

        #endregion
    }
}
