using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.IO;

namespace Logica
{
    public class L_ExportarExcel
    {
        public void ExportarHorario(List<FilaHorarioGrilla> datosGrilla, string rutaDestino, string tituloHorario = "HORARIO DE CLASES", string hexColor = "#663399")
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Horario");
                GenerarHoja(worksheet, datosGrilla, tituloHorario, hexColor);
                workbook.SaveAs(rutaDestino);
            }
        }

        public void ExportarHorariosMasivos(Dictionary<string, List<FilaHorarioGrilla>> datosPorSeccion, string rutaDestino, string tituloBase = "HORARIO", string[] colores = null)
        {
            using (var workbook = new XLWorkbook())
            {
                int colorIndex = 0;
                string[] palette = colores ?? new string[] { "#663399", "#2E8B57", "#4682B4", "#B22222" };

                foreach (var seccion in datosPorSeccion)
                {
                    // Excel limita nombres de hoja a 31 chars
                    string safeName = seccion.Key.Replace(":", "").Replace("/", "");
                    if (safeName.Length > 30) safeName = safeName.Substring(0, 30);

                    var worksheet = workbook.Worksheets.Add(safeName);
                    string color = palette[colorIndex % palette.Length];

                    GenerarHoja(worksheet, seccion.Value, $"{tituloBase} - SECCIÓN {seccion.Key}", color);

                    colorIndex++;
                }
                workbook.SaveAs(rutaDestino);
            }
        }

        private void GenerarHoja(IXLWorksheet worksheet, List<FilaHorarioGrilla> datosGrilla, string tituloHorario, string hexColor)
        {
            worksheet.Cell("B2").Value = "REPÚBLICA BOLIVARIANA DE VENEZUELA";
            worksheet.Cell("B3").Value = "UNIVERSIDAD NACIONAL EXPERIMENTAL POLITÉCNICA DE LA FUERZA ARMADA NACIONAL";
            worksheet.Cell("B4").Value = "NÚCLEO APURE - SAN FERNANDO";
            worksheet.Cell("B5").Value = "INGENIERÍA DE SISTEMAS DIURNO";

            var rangoEncabezado = worksheet.Range("B2:H5");
            rangoEncabezado.Style.Font.Bold = true;
            rangoEncabezado.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            worksheet.Cell("B7").Value = tituloHorario;
            worksheet.Range("B7:H7").Merge().Style
                .Font.SetFontSize(14)
                .Font.SetBold(true)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            int filaInicio = 9;
            string[] cabeceras = { "HORA", "LUNES", "MARTES", "MIÉRCOLES", "JUEVES", "VIERNES", "SÁBADO" };

            for (int i = 0; i < cabeceras.Length; i++)
            {
                var celda = worksheet.Cell(filaInicio, i + 2);
                celda.Value = cabeceras[i];
                celda.Style.Fill.BackgroundColor = XLColor.FromHtml("#B0C4DE");
                celda.Style.Font.Bold = true;
                celda.Style.Border.OutsideBorder = XLBorderStyleValues.Thick;
                celda.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            }

            int filaInicialDatos = filaInicio + 1;
            int totalFilas = datosGrilla.Count;
            int totalViernes = 7;

            bool[,] procesado = new bool[totalFilas, totalViernes + 2];

            for (int r = 0; r < totalFilas; r++)
            {
                var celdaHora = worksheet.Cell(filaInicialDatos + r, 2);
                celdaHora.Value = datosGrilla[r].Hora;
                celdaHora.Style.Font.Bold = true;
                celdaHora.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                celdaHora.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            }

            for (int c = 3; c <= 8; c++)
            {
                for (int r = 0; r < totalFilas; r++)
                {
                    if (procesado[r, c]) continue;

                    string valorActual = ObtenerValorColumna(datosGrilla[r], c);

                    if (string.IsNullOrEmpty(valorActual))
                    {
                        procesado[r, c] = true;
                        continue;
                    }

                    int k = r + 1;
                    int span = 1;
                    while (k < totalFilas)
                    {
                        string valorSiguiente = ObtenerValorColumna(datosGrilla[k], c);
                        if (valorSiguiente == valorActual)
                        {
                            span++;
                            procesado[k, c] = true;
                            k++;
                        }
                        else
                        {
                            break;
                        }
                    }

                    var celdaInicio = worksheet.Cell(filaInicialDatos + r, c);
                    celdaInicio.Value = valorActual;
                    celdaInicio.Style.Alignment.WrapText = true;
                    celdaInicio.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    celdaInicio.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    celdaInicio.Style.Fill.BackgroundColor = XLColor.FromHtml(hexColor);
                    celdaInicio.Style.Font.FontColor = XLColor.White;
                    celdaInicio.Style.Font.Bold = true;

                    if (span > 1)
                    {
                        worksheet.Range(filaInicialDatos + r, c, filaInicialDatos + r + span - 1, c).Merge();
                    }

                    procesado[r, c] = true;
                }
            }

            int filaFinal = filaInicialDatos + totalFilas - 1;
            var rangoTabla = worksheet.Range(filaInicio, 2, filaFinal, 8);
            rangoTabla.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            rangoTabla.Style.Border.OutsideBorder = XLBorderStyleValues.Thick;

            worksheet.Column(2).Width = 15;
            for (int c = 3; c <= 8; c++) worksheet.Column(c).Width = 25;
        }

        private string ObtenerValorColumna(FilaHorarioGrilla fila, int colIndex)
        {
            switch (colIndex)
            {
                case 3: return fila.Lunes;
                case 4: return fila.Martes;
                case 5: return fila.Miercoles;
                case 6: return fila.Jueves;
                case 7: return fila.Viernes;
                case 8: return fila.Sabado;
                default: return "";
            }
        }
    }
}