using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Errores
    {
        public bool EstadoError { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        private static Errores? _actual;
        public static Errores Actual
        {
            get => _actual ?? new Errores();
            set => _actual = value;
        }
    }
}