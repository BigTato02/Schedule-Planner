using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Asignaturas
    {
        public string NombreAsignatura { get; set; } = string.Empty;
        public string Codigo { get; set; } = "SIN-COD";
        public int Semestre { get; set; }
        public int HorasSemanales { get; set; } 
        public int CedulaAsignada = 0;
        public string Seccion { get; set; } = string.Empty;
        public int? IdUsuario { get; set; }
    }
}
