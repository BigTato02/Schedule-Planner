using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Restricciones
    {
        public int IdRestriccion { get; set; }
        public string TipoObjetivo { get; set; } = string.Empty; 
        public int IdObjetivo { get; set; }
        public int IdPeriodo { get; set; }
    }
}
