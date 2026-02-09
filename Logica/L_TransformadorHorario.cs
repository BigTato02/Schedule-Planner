using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Logica
{
    public class FilaHorarioGrilla
    {
        public string Hora { get; set; } 
        public string Lunes { get; set; } = string.Empty;
        public string Martes { get; set; } = string.Empty;
        public string Miercoles { get; set; } = string.Empty;
        public string Jueves { get; set; } = string.Empty;
        public string Viernes { get; set; } = string.Empty;
        public string Sabado { get; set; } = string.Empty;
    }

    public class L_TransformadorHorario
    {
        public List<FilaHorarioGrilla> ConvertirAGrilla(List<Horarios> datosRaw)
        {
            var grilla = new List<FilaHorarioGrilla>();

            TimeSpan cursorHora = new TimeSpan(7, 0, 0);

            for (int i = 0; i < 14; i++)
            {
                TimeSpan finBloque = cursorHora.Add(new TimeSpan(0, 45, 0));

                var fila = new FilaHorarioGrilla
                {
                    Hora = $"{cursorHora:hh\\:mm}/{finBloque:hh\\:mm}"
                };

                fila.Lunes = ObtenerContenidoCelda(datosRaw, cursorHora, finBloque, "Lunes");
                fila.Martes = ObtenerContenidoCelda(datosRaw, cursorHora, finBloque, "Martes");
                fila.Miercoles = ObtenerContenidoCelda(datosRaw, cursorHora, finBloque, "Miércoles"); 
                fila.Jueves = ObtenerContenidoCelda(datosRaw, cursorHora, finBloque, "Jueves");
                fila.Viernes = ObtenerContenidoCelda(datosRaw, cursorHora, finBloque, "Viernes");
                fila.Sabado = ObtenerContenidoCelda(datosRaw, cursorHora, finBloque, "Sábado");

                grilla.Add(fila);
                cursorHora = finBloque;
            }

            return grilla;
        }

        private string ObtenerContenidoCelda(List<Horarios> datos, TimeSpan inicioBloque, TimeSpan finBloque, string dia)
        {
            var match = datos.FirstOrDefault(h => 
                (h.DiaSemana == dia || h.DiaSemana == dia.Replace("é", "e").Replace("á", "a")) &&
                (h.HoraInicio < finBloque && h.HoraFin > inicioBloque)
            ); 
            
            if (match == null) return String.Empty;

            return match.NombreAsignatura;
        }
    }
}
