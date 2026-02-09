using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentacion.Funciones
{
    internal class AlternarVisibilidadClave
    {
        static internal void Start(PictureBox visible, PictureBox oculto, TextBox clave)
        {
            if (oculto.Visible == true)
            {
                oculto.Visible = false;
                visible.Visible = true;
                clave.UseSystemPasswordChar = false;
            }
            else 
            {
                oculto.Visible = true;
                visible.Visible = false;
                clave.UseSystemPasswordChar = true;

            }
        }
    }

}