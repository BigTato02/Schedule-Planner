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
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Presentacion.Views
{
    public partial class EditarDocentes : UserControl
    {

        #region Atributos
        public string Nombre = string.Empty;
        public string Apellido = string.Empty;
        public int CedulaActual = 0;
        private bool visible = true;
        private bool oculto = false;
        #endregion

        #region Instancias
        private L_Docentes ldocentes = new L_Docentes();
        private L_Asignaturas lAsignaturas = new L_Asignaturas();
        private Errores errores = new Errores();
        #endregion

        public EditarDocentes()
        {
            InitializeComponent();
        }

        //Eventos

        #region Load
        private void EditarDocentes_Load(object sender, EventArgs e)
        {
            TxtNombre.Text = Nombre;
            TxtApellido.Text = Apellido;
            ucHorario.CargarDisponibilidad(CedulaActual); 
            ucHorario.Show(); 
        }
        #endregion

        #region MouseDown

        private void PnlSuperior_MouseDown(object sender, MouseEventArgs e)
        {
            Form form = this.FindForm()!;
            MoverFormulario.ReleaseCapture();
            MoverFormulario.SendMessage(form.Handle, MoverFormulario.WM_NCLBUTTONDOWN, (IntPtr)MoverFormulario.HT_CAPTION, IntPtr.Zero);
        }

        #endregion

        //Botones

        #region Boton para confirmar la edicion
        private async void BtnConfirmar_Click(object sender, EventArgs e)
        {
            //Validar campos vacios

            if (!ValidarCampos())
                return;

            LabelStateUtil.SetStatus(LblEstado, "Editando datos de docente...", Color.Black);
            LabelStateUtil.SetVisibilidad(LblEstado, visible);
            BtnConfirmar.Enabled = false;

            Docentes docente = new Docentes()
            {
                Nombre = TxtNombre.Text,
                Apellido = TxtApellido.Text,
                Cedula = CedulaActual
            };

            errores = await ldocentes.UpdateDocente(docente);
            await Task.Delay(100);
            if (errores.EstadoError)
            {
                // Guardar Disponibilidad
                try { ucHorario.GuardarDisponibilidad(docente.Cedula); }
                catch (Exception ex) { MessageBox.Show("Error al guardar disponibilidad: " + ex.Message); }

                //errores = await lAsignaturas.UpdateAsignacion(docente.Cedula, CedulaActual);
                LabelStateUtil.SetStatus(LblEstado, "Datos y Disponibilidad actualizados", Color.Green);
                await Task.Delay(3000);
                LabelStateUtil.SetVisibilidad(LblEstado, oculto);

                this.FindForm()!.Close();
            }
            else if (errores.Mensaje.Contains("registrado"))
            {
                LabelStateUtil.SetStatus(LblEstado, errores.Mensaje, Color.Red);
                BtnConfirmar.Enabled = true;
            }
            else
            {
                MessageBox.Show($"{errores.Mensaje}", "Confirmación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                BtnConfirmar.Enabled = true;
            }
        }
        #endregion

        #region Boton para volver

        private void BtnVolver_Click(object sender, EventArgs e)
        {
            Form form = this.FindForm()!;
            form?.Close();
        }

        #endregion

        //Validacion de campos vacios

        #region Error Provider
        private bool ValidarCampos()
        {
            Dictionary<Control, string> campos = new Dictionary<Control, string>
            {
                { TxtNombre, "Nombre"},
                { TxtApellido, "Apellido"}
            };

            return CamposVacios.Start(campos, ErrValidar);
        }

        #endregion
    }
}