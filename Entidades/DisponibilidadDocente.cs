using System;

namespace Entidades
{
    public class DisponibilidadDocente
    {
        public int Id { get; set; }
        public int CedulaDocente { get; set; } 
        public string DiaSemana { get; set; } 
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }

        public string Descripcion => $"{DiaSemana}: {HoraInicio:hh\\:mm} - {HoraFin:hh\\:mm}";
    }
}
