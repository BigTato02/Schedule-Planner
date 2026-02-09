using Datos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Logica
{
    public class L_GeneradorHorarios
    {
        private readonly D_Disponibilidad _dDisponibilidad = new D_Disponibilidad();
        private readonly D_Periodos _dPeriodos = new D_Periodos();
        private readonly D_Restricciones _dRestricciones = new D_Restricciones();
        private readonly D_Asignaturas _dAsignaturas = new D_Asignaturas();
        private readonly D_Docentes _dDocentes = new D_Docentes();
        private readonly D_Horarios _dHorarios = new D_Horarios();

        private List<Periodos> _todosLosPeriodos;
        private List<Restricciones> _todasRestricciones;
        private List<Docentes> _todosLosDocentes;

        private HashSet<string> _ocupacionDocente;
        private HashSet<string> _ocupacionSeccion;
        private HashSet<string> _claseDiariaAsignacion;
        private Dictionary<int, int> _mapaSiguientes;

        private Dictionary<int, List<DisponibilidadDocente>> _disponibilidadCache;

        private async Task CargarDisponibilidadMasiva(List<Docentes> docentes)
        {
            _disponibilidadCache = new Dictionary<int, List<DisponibilidadDocente>>();
            foreach (var doc in docentes)
            {
                var bloques = _dDisponibilidad.GetDisponibilidadPorDocente(doc.Cedula);
                if (bloques.Count > 0)
                {
                    _disponibilidadCache[doc.Cedula] = bloques;
                }
            }
            await Task.CompletedTask;
        }

        public async Task<string> ValidarConfiguracionPrevia()
        {
            try
            {
                var periodos = await _dPeriodos.ReadPeriodos();
                if (periodos == null || periodos.Count == 0)
                    return "No hay periodos académicos configurados. Por favor configure los periodos (bloques horarios) antes de generar.";

                var asignaciones = await _dAsignaturas.ReadAsignaciones();
                if (asignaciones == null || asignaciones.Count == 0)
                    return "No hay asignaciones académicas (Carga Académica) registradas. Debe asignar materias a docentes antes de generar.";

                var docentes = await _dDocentes.ReadDocentes();
                if (docentes == null || docentes.Count == 0)
                    return "No hay docentes registrados en el sistema.";

                return "OK";
            }
            catch (Exception ex)
            {
                return "Error al validar configuración: " + ex.Message;
            }
        }

        public async Task<Errores> GenerarHorarioAutomatico(int semestre, string seccion, bool ignorarDocentes = false)
        {
            Errores resultado = new Errores();
            try
            {
                _todosLosPeriodos = await _dPeriodos.ReadPeriodos();
                _todosLosPeriodos = _todosLosPeriodos.OrderBy(x => x.DiaSemana).ThenBy(x => x.HoraInicio).ToList();
                PrecalcularAdyacencia();

                _todasRestricciones = await _dRestricciones.ReadRestricciones();
                var asignacionesTodas = await _dAsignaturas.ReadAsignaciones();
                _todosLosDocentes = await _dDocentes.ReadDocentes();

                var asignacionesFiltradas = asignacionesTodas
                    .Where(a => a.Semestre == semestre && a.Seccion == seccion)
                    .ToList();

                if (asignacionesFiltradas.Count == 0)
                    throw new Exception($"No se encontraron asignaciones para el Semestre {semestre} Sección {seccion}.");

                if (!ignorarDocentes)
                {
                    await CargarDisponibilidadMasiva(_todosLosDocentes);
                }

                if (_todosLosPeriodos.Count == 0)
                    throw new Exception("Faltan datos base (Periodos) para generar.");

                await _dHorarios.EliminarHorariosPorSeccion(semestre, seccion);

                _ocupacionDocente = new HashSet<string>();
                _ocupacionSeccion = new HashSet<string>();
                _claseDiariaAsignacion = new HashSet<string>();

                List<Horarios> horarioFinal = new List<Horarios>();
                List<string> erroresGeneracion = new List<string>();

                var colaOrdenada = asignacionesFiltradas
                    .OrderByDescending(a =>
                    {
                        if (a.NombreAsignatura.ToUpper().Contains("GERENCIA")) return 100;
                        return 0;
                    })
                    .ThenByDescending(a =>
                    {

                        var bloques = GetPatronDistribucion(a);
                        return bloques.Count > 0 ? bloques.Max() : 0;
                    })
                    .ThenByDescending(a => a.HorasSemanales)
                    .ToList();


                Random rnd = new Random();

                foreach (var asignacion in colaOrdenada)
                {
                    var infoDocente = _todosLosDocentes.FirstOrDefault(d => d.Cedula == asignacion.CedulaAsignada);

                    int horasRequeridasOriginales = asignacion.HorasSemanales > 0 ? asignacion.HorasSemanales : 4;

                    List<int> bloquesRequeridos = GetPatronDistribucion(asignacion);

                    if (!ignorarDocentes && infoDocente != null && _disponibilidadCache.ContainsKey(infoDocente.Cedula))
                    {
                        int bloquesDocente = _disponibilidadCache[infoDocente.Cedula].Count;
                        if (bloquesDocente < horasRequeridasOriginales)
                        {

                            erroresGeneracion.Insert(0, $"[CRITICO] {asignacion.NombreAsignatura}: Docente solo tiene {bloquesDocente}h disponibles, requiere {horasRequeridasOriginales}h. (Faltan {horasRequeridasOriginales - bloquesDocente}h)");
                        }
                    }

                    var periodosCandidatos = _todosLosPeriodos.ToList();


                    if (!ignorarDocentes && infoDocente != null && _disponibilidadCache.ContainsKey(infoDocente.Cedula))
                    {
                        var disp = _disponibilidadCache[infoDocente.Cedula];

                        periodosCandidatos = periodosCandidatos.Where(p =>
                            disp.Any(d => NormalizarDia(d.DiaSemana) == NormalizarDia(p.DiaSemana) &&
                                          p.HoraInicio >= d.HoraInicio &&
                                          p.HoraFin <= d.HoraFin)
                        ).ToList();
                    }

                    if (periodosCandidatos.Count == 0)
                    {
                        erroresGeneracion.Add($"[FALLO] {asignacion.NombreAsignatura}: No hay periodos candidatos (¿Docente sin disponibilidad válida?)");
                        continue;
                    }


                    foreach (var tamanoBloque in bloquesRequeridos)
                    {

                        var candidatos = periodosCandidatos.OrderBy(x => rnd.Next()).ToList();

                        var mejorSlot = EncontrarMejorBloque(asignacion, infoDocente, candidatos, tamanoBloque, ignorarDocentes);

                        if (mejorSlot != null)
                        {
                            int idActual = mejorSlot.IdPeriodo;
                            for (int i = 0; i < tamanoBloque; i++)
                            {
                                var periodoObj = _todosLosPeriodos.First(p => p.IdPeriodo == idActual);
                                MarcarOcupado(asignacion, periodoObj, ignorarDocentes);
                                horarioFinal.Add(new Horarios
                                {
                                    IdAsignacion = asignacion.IdAsignacion,
                                    IdPeriodo = periodoObj.IdPeriodo
                                });

                                if (_mapaSiguientes.ContainsKey(idActual)) idActual = _mapaSiguientes[idActual];
                            }
                        }
                        else
                        {

                            erroresGeneracion.Add($"Asig: {asignacion.NombreAsignatura} (Faltó un bloque de {tamanoBloque} horas)");
                        }
                    }


                    int horasAsignadas = horarioFinal.Count(h => h.IdAsignacion == asignacion.IdAsignacion);

                    if (horasAsignadas < horasRequeridasOriginales)
                    {

                        bool yaReportado = erroresGeneracion.Any(e => e.Contains(asignacion.NombreAsignatura) && (e.Contains("CRITICO") || e.Contains("INCOMPLETO")));
                        if (!yaReportado)
                        {
                            erroresGeneracion.Add($"Asig: {asignacion.NombreAsignatura} (INCOMPLETO: Asignadas {horasAsignadas}h de {horasRequeridasOriginales}h)");
                        }
                    }
                }

                if (horarioFinal.Count > 0)
                {
                    await _dHorarios.InsertarHorariosMasivos(horarioFinal);

                    resultado.EstadoError = true;
                    if (erroresGeneracion.Count == 0)
                        resultado.Mensaje = "Horario generado con éxito.";
                    else
                        resultado.Mensaje = "Generación parcial. Conflictos:\n" + string.Join("\n", erroresGeneracion.Take(5));
                }
                else
                {
                    resultado.EstadoError = false;
                    resultado.Mensaje = "No se pudo generar horario.";
                }

            }
            catch (Exception ex)
            {
                resultado.EstadoError = false;
                resultado.Mensaje = "Error crítico: " + ex.Message;
            }
            return resultado;
        }

        public async Task<Errores> GenerarHorariosAutomaticosTodos(bool ignorarDocentes = false)
        {
            Errores resultado = new Errores();
            try
            {
                _todosLosPeriodos = await _dPeriodos.ReadPeriodos();
                _todosLosPeriodos = _todosLosPeriodos.OrderBy(x => x.DiaSemana).ThenBy(x => x.HoraInicio).ToList();
                PrecalcularAdyacencia();

                _todasRestricciones = await _dRestricciones.ReadRestricciones();
                var asignacionesTodas = await _dAsignaturas.ReadAsignaciones();
                _todosLosDocentes = await _dDocentes.ReadDocentes();

                if (asignacionesTodas == null || asignacionesTodas.Count == 0)
                    throw new Exception("No se encontraron asignaciones para generar horarios.");

                if (!ignorarDocentes)
                {
                    await CargarDisponibilidadMasiva(_todosLosDocentes);
                }

                if (_todosLosPeriodos.Count == 0)
                    throw new Exception("Faltan datos base (Periodos) para generar.");

                await _dHorarios.EliminarTodosLosHorarios();

                _ocupacionDocente = new HashSet<string>();
                _ocupacionSeccion = new HashSet<string>();
                _claseDiariaAsignacion = new HashSet<string>();

                List<Horarios> horarioFinal = new List<Horarios>();
                List<string> erroresGeneracion = new List<string>();

                var colaOrdenada = asignacionesTodas
                    .OrderByDescending(a => a.HorasSemanales)
                    .ThenBy(a => a.Semestre)
                    .ThenBy(a => a.Seccion)
                    .ToList();

                Random rnd = new Random();

                foreach (var asignacion in colaOrdenada)
                {
                    var infoDocente = _todosLosDocentes.FirstOrDefault(d => d.Cedula == asignacion.CedulaAsignada);

                    int horasRequeridasOriginales = asignacion.HorasSemanales > 0 ? asignacion.HorasSemanales : 4;

                    List<int> bloquesRequeridos = GetPatronDistribucion(asignacion);

                    if (!ignorarDocentes && infoDocente != null && _disponibilidadCache.ContainsKey(infoDocente.Cedula))
                    {
                        int bloquesDocente = _disponibilidadCache[infoDocente.Cedula].Count;
                        if (bloquesDocente < horasRequeridasOriginales)
                        {
                            erroresGeneracion.Insert(0, $"[CRITICO] {asignacion.NombreAsignatura}: Docente solo tiene {bloquesDocente}h disponibles, requiere {horasRequeridasOriginales}h. (Faltan {horasRequeridasOriginales - bloquesDocente}h)");
                        }
                    }

                    var periodosCandidatos = _todosLosPeriodos.ToList();

                    if (!ignorarDocentes && infoDocente != null && _disponibilidadCache.ContainsKey(infoDocente.Cedula))
                    {
                        var disp = _disponibilidadCache[infoDocente.Cedula];

                        periodosCandidatos = periodosCandidatos.Where(p =>
                            disp.Any(d => NormalizarDia(d.DiaSemana) == NormalizarDia(p.DiaSemana) &&
                                          p.HoraInicio >= d.HoraInicio &&
                                          p.HoraFin <= d.HoraFin)
                        ).ToList();
                    }

                    if (periodosCandidatos.Count == 0)
                    {
                        erroresGeneracion.Add($"[FALLO] {asignacion.NombreAsignatura}: No hay periodos candidatos (¿Docente sin disponibilidad válida?)");
                        continue;
                    }

                    foreach (var tamanoBloque in bloquesRequeridos)
                    {
                        var candidatos = periodosCandidatos.OrderBy(x => rnd.Next()).ToList();

                        var mejorSlot = EncontrarMejorBloque(asignacion, infoDocente, candidatos, tamanoBloque, ignorarDocentes);

                        if (mejorSlot != null)
                        {
                            int idActual = mejorSlot.IdPeriodo;
                            for (int i = 0; i < tamanoBloque; i++)
                            {
                                var periodoObj = _todosLosPeriodos.First(p => p.IdPeriodo == idActual);
                                MarcarOcupado(asignacion, periodoObj, ignorarDocentes);
                                horarioFinal.Add(new Horarios
                                {
                                    IdAsignacion = asignacion.IdAsignacion,
                                    IdPeriodo = periodoObj.IdPeriodo
                                });

                                if (_mapaSiguientes.ContainsKey(idActual)) idActual = _mapaSiguientes[idActual];
                            }
                        }
                        else
                        {
                            erroresGeneracion.Add($"Asig: {asignacion.NombreAsignatura} ({asignacion.SeccionCompleta}) (Faltó un bloque de {tamanoBloque} horas)");
                        }
                    }

                    int horasAsignadas = horarioFinal.Count(h => h.IdAsignacion == asignacion.IdAsignacion);

                    if (horasAsignadas < horasRequeridasOriginales)
                    {
                        bool yaReportado = erroresGeneracion.Any(e => e.Contains(asignacion.NombreAsignatura) && (e.Contains("CRITICO") || e.Contains("INCOMPLETO")));
                        if (!yaReportado)
                        {
                            erroresGeneracion.Add($"Asig: {asignacion.NombreAsignatura} ({asignacion.SeccionCompleta}) (INCOMPLETO: Asignadas {horasAsignadas}h de {horasRequeridasOriginales}h)");
                        }
                    }
                }

                if (horarioFinal.Count > 0)
                {
                    await _dHorarios.InsertarHorariosMasivos(horarioFinal);

                    resultado.EstadoError = true;
                    if (erroresGeneracion.Count == 0)
                        resultado.Mensaje = "Horarios generados con éxito.";
                    else
                        resultado.Mensaje = "Generación parcial. Conflictos:\n" + string.Join("\n", erroresGeneracion.Take(8));
                }
                else
                {
                    resultado.EstadoError = false;
                    resultado.Mensaje = "No se pudieron generar horarios.";
                }
            }
            catch (Exception ex)
            {
                resultado.EstadoError = false;
                resultado.Mensaje = "Error crítico: " + ex.Message;
            }
            return resultado;
        }

        private Periodos EncontrarMejorSlot(Asignaciones asig, Docentes doc, List<Periodos> candidatos, bool ignorarDocentes)
        {
            foreach (var p in candidatos)
            {
                if (EsValido(asig, doc, p, ignorarDocentes))
                {
                    return p;
                }
            }
            return null;
        }

        private bool EsValido(Asignaciones asig, Docentes doc, Periodos per, bool ignorarDocentes)
        {
            if (!ignorarDocentes)
            {
                if (_ocupacionDocente.Contains($"{asig.CedulaAsignada}-{per.IdPeriodo}")) return false;
            }

            string keySeccion = $"{asig.Semestre}-{asig.Seccion}-{per.IdPeriodo}";
            if (_ocupacionSeccion.Contains(keySeccion)) return false;

            if (_claseDiariaAsignacion != null)
            {
                string keyClase = $"{asig.IdAsignacion}-{NormalizarDia(per.DiaSemana)}";
                if (_claseDiariaAsignacion.Contains(keyClase)) return false;
            }

            if (!ignorarDocentes && doc != null)
            {
                if (!_disponibilidadCache.ContainsKey(doc.Cedula)) return false;

                var bloquesValidos = _disponibilidadCache[doc.Cedula];
                bool encaja = bloquesValidos.Any(b =>
                    NormalizarDia(b.DiaSemana) == NormalizarDia(per.DiaSemana) &&
                    per.HoraInicio >= b.HoraInicio &&
                    per.HoraFin <= b.HoraFin
                );

                if (!encaja) return false;
            }

            return true;
        }

        private void MarcarOcupado(Asignaciones asig, Periodos per, bool ignorarDocentes)
        {
            if (!ignorarDocentes)
            {
                _ocupacionDocente.Add($"{asig.CedulaAsignada}-{per.IdPeriodo}");
            }
            _ocupacionSeccion.Add($"{asig.Semestre}-{asig.Seccion}-{per.IdPeriodo}");

            string keyClase = $"{asig.IdAsignacion}-{NormalizarDia(per.DiaSemana)}";
            _claseDiariaAsignacion.Add(keyClase);
        }

        private void PrecalcularAdyacencia()
        {
            _mapaSiguientes = new Dictionary<int, int>();

            for (int i = 0; i < _todosLosPeriodos.Count - 1; i++)
            {
                var actual = _todosLosPeriodos[i];
                var siguiente = _todosLosPeriodos[i + 1];

                if (actual.DiaSemana == siguiente.DiaSemana && actual.HoraFin == siguiente.HoraInicio)
                {
                    _mapaSiguientes[actual.IdPeriodo] = siguiente.IdPeriodo;
                }
            }
        }

        private Periodos EncontrarMejorBloque(Asignaciones asig, Docentes doc, List<Periodos> candidatos, int tamanoBloque, bool ignorarDocentes)
        {
            var candidatosOrdenados = candidatos.OrderByDescending(p =>
            {
                if (VerificarSiCabeBloque(p, asig, doc, tamanoBloque, ignorarDocentes)) return 100;
                return -100;
            }).ToList();

            foreach (var p in candidatosOrdenados)
            {
                if (VerificarSiCabeBloque(p, asig, doc, tamanoBloque, ignorarDocentes))
                {
                    return p;
                }
            }
            return null;
        }

        private bool VerificarSiCabeBloque(Periodos start, Asignaciones asig, Docentes doc, int tamano, bool ignorarDocentes)
        {
            int currentId = start.IdPeriodo;

            for (int i = 0; i < tamano; i++)
            {
                var periodoActual = _todosLosPeriodos.FirstOrDefault(p => p.IdPeriodo == currentId);
                if (periodoActual == null) return false;

                if (!EsValido(asig, doc, periodoActual, ignorarDocentes)) return false;

                if (i < tamano - 1)
                {
                    if (!_mapaSiguientes.ContainsKey(currentId)) return false;
                    currentId = _mapaSiguientes[currentId];
                }
            }
            return true;
        }

        private List<int> GetPatronDistribucion(Asignaciones asig)
        {
            string nombre = asig.NombreAsignatura.ToUpper();
            int horas = asig.HorasSemanales;

            switch (horas)
            {
                case 8: return new List<int> { 3, 3, 2 };
                case 7: return new List<int> { 4, 3 };
                case 6: return new List<int> { 3, 3 };
                case 5: return new List<int> { 3, 2 };
                case 4: return new List<int> { 4 };
                case 3: return new List<int> { 3 };
                case 2: return new List<int> { 2 };
                case 1: return new List<int> { 1 };
                default:
                    List<int> bloques = new List<int>();
                    while (horas >= 2) { bloques.Add(2); horas -= 2; }
                    if (horas > 0) bloques.Add(1);
                    return bloques;
            }
        }
        private string NormalizarDia(string dia)
        {
            if (string.IsNullOrEmpty(dia)) return "";
            return dia.ToUpper().Trim()
                .Replace("Á", "A")
                .Replace("É", "E")
                .Replace("Í", "I")
                .Replace("Ó", "O")
                .Replace("Ú", "U");
        }
    }
}
