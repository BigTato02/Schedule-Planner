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
    public partial class Index : UserControl
    {

        #region Actualizar reloj

        private readonly System.Windows.Forms.Timer? timer;
        public Index()
        {
            InitializeComponent();

            timer = new System.Windows.Forms.Timer { Interval = 1000 };

            timer.Tick += (_, _) => ActualizarReloj();

            ActualizarReloj();
            timer.Start();
        }

        private void ActualizarReloj()
        {
            LblHora.Text = DateTime.Now.ToString("HH:mm:ss");
            LblFecha.Text = $"{DateTime.Now:dddd,d} de {DateTime.Now:MMMM} del {DateTime.Now:yyyy}";
        }

        #endregion 

        #region Evento Resize
        private void Index_Resize(object sender, EventArgs e)
        {
            int ancho = ClientSize.Width;
            int alto = ClientSize.Height;

            //100%

            PnlSeparacion.Height = (int)(alto * 0.05); //5%
            TlpLogo.Height = (int)(alto * 0.65); //65%
            TlpDateTime.Height = (int)(alto * 0.30); //30%
     
       }

        #endregion
    }
}
