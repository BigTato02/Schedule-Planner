using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Asignaciones
    {
        public int IdAsignacion { get; set; }
        public string NombreAsignatura { get; set; } = string.Empty;
        public int Semestre = 0;
        public string Seccion { get; set; } = string.Empty;
        public int CedulaAsignada = 0;
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        
        public int HorasSemanales { get; set; } = 2; 
        public int? IdUsuario { get; set; } 
        public string NombreUsuario { get; set; } = string.Empty;
        public string ApellidoUsuario { get; set; } = string.Empty;

        public string SeccionCompleta 
        { 
            get 
            {
                string sem = Semestre.ToString("00") + "S";
                return $"{sem}-2603-{Seccion}";
            } 
        }
    }
}
