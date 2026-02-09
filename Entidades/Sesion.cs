using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Sesion
    {
        public int IdUsuario { get; set; }
        public string Usuario { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Cedula { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Genero { get; set; } = string.Empty;

        public string Rol { get; set; } = string.Empty;
        private static Sesion? _actual;
        public static Sesion Actual
        {
            get => _actual ?? new Sesion();
            set => _actual = value;
        }
    }
}
