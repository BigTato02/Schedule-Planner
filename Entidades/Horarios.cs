using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Horarios
    {
        public int IdHorario { get; set; }
        public int IdAsignacion { get; set; }
        public int IdPeriodo { get; set; }
        
        public string DiaSemana { get; set; } = string.Empty;
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }
        public string NombreDocente { get; set; } = string.Empty;
        public string NombreAsignatura { get; set; } = string.Empty;
        public string CodigoAsignatura { get; set; } = string.Empty; 
        public string Seccion { get; set; } = string.Empty;
    }
}
