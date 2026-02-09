using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Periodos
    {
        public int IdPeriodo { get; set; }
        public string DiaSemana { get; set; } = string.Empty;
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }
        public string Turno { get; set; } = string.Empty;

        public string Descripcion => $"{DiaSemana} {HoraInicio:hh\\:mm} - {HoraFin:hh\\:mm} ({Turno})";
    }
}
