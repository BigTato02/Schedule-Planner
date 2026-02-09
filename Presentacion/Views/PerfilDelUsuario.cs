using Entidades;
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
    public partial class PerfilDelUsuario : UserControl
    {
        public PerfilDelUsuario()
        {
            InitializeComponent();
        }

        //Eventos

        #region Load
        private void PerfilDelUsuario_Load(object sender, EventArgs e)
        {
            TxtNombre.Text = Sesion.Actual.Nombre;
            TxtApellido.Text = Sesion.Actual.Apellido;
            TxtCargo.Text = Sesion.Actual.Rol;
            TxtUsuario.Text = Sesion.Actual.Usuario;
            TxtTelefono.Text = Sesion.Actual.Telefono;
            TxtCedula.Text = Sesion.Actual.Cedula;
            TxtGenero.Text = Sesion.Actual.Genero;
            TxtEmail.Text = Sesion.Actual.Email;
        }
        #endregion

        #region Resize
        private void PerfilDelUsuario_Resize(object sender, EventArgs e)
        {
            int ancho = ClientSize.Width;
            int alto = ClientSize.Height;

            //Distribuir el 100%

            TlpImagen.Height = (int)(alto * 0.40); //40%
            
            TlpDatosPersonales.Height = (int)(alto * 0.55); //55%

            PnlEspacioAbajo.Height = (int)(alto * 0.05); //5%
        }
        #endregion
    }
}
