using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Logica
{
    public class L_ExportarPDF
    {
        public L_ExportarPDF()
        {
            QuestPDF.Settings.License = LicenseType.Community;
        }

        public void ExportarHorario(List<FilaHorarioGrilla> datosGrilla, string rutaDestino, string tituloHorario = "HORARIO DE CLASES", string hexColor = "#663399")
        {
            Document.Create(container =>
            {
                container.Page(page =>
                {
                    ConfigurarPagina(page, datosGrilla, tituloHorario, hexColor);
                });
            })
            .GeneratePdf(rutaDestino);
        }

        public void ExportarHorariosMasivos(Dictionary<string, List<FilaHorarioGrilla>> datosPorSeccion, string rutaDestino, string tituloBase = "HORARIO", string[] colores = null)
        {
            Document.Create(container =>
            {
                int colorIndex = 0;
                string[] palette = colores ?? new string[] { "#663399", "#2E8B57", "#4682B4", "#B22222" };

                foreach (var seccion in datosPorSeccion)
                {
                    container.Page(page =>
                    {
                        string color = palette[colorIndex % palette.Length];
                        ConfigurarPagina(page, seccion.Value, $"{tituloBase} - SECCIÓN {seccion.Key}", color);
                    });
                    colorIndex++;
                }
            })
            .GeneratePdf(rutaDestino);
        }

        private void ConfigurarPagina(PageDescriptor page, List<FilaHorarioGrilla> datosGrilla, string tituloHorario, string hexColor)
        {
            page.Size(PageSizes.A4.Landscape());
            page.Margin(2, Unit.Centimetre);
            page.PageColor(Colors.White);
            page.DefaultTextStyle(x => x.FontSize(10));

            page.Header().Element(header => ComponerEncabezado(header, tituloHorario));

            page.Content().PaddingVertical(1, Unit.Centimetre).Element(content => ComponerTabla(content, datosGrilla, hexColor));
        }

        private void ComponerEncabezado(IContainer container, string titulo)
        {
            container.Column(column =>
            {
                column.Item().AlignCenter().Text("REPÚBLICA BOLIVARIANA DE VENEZUELA").Bold();
                column.Item().AlignCenter().Text("UNIVERSIDAD NACIONAL EXPERIMENTAL POLITÉCNICA DE LA FUERZA ARMADA NACIONAL").Bold();
                column.Item().AlignCenter().Text("NÚCLEO APURE - SAN FERNANDO").Bold();
                column.Item().AlignCenter().Text("INGENIERÍA DE SISTEMAS DIURNO").Bold();

                column.Item().PaddingTop(10).AlignCenter().Text(titulo).FontSize(16).Bold().FontColor(Colors.Blue.Medium);
            });
        }

        private void ComponerTabla(IContainer container, List<FilaHorarioGrilla> datos, string hexColor)
        {
            int rows = datos.Count;
            int cols = 7;
            int[,] spans = new int[rows, cols];

            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                    spans[r, c] = 1;

            for (int c = 1; c < cols; c++)
            {
                for (int r = 0; r < rows; r++)
                {
                    if (spans[r, c] == 0) continue;

                    string valActual = ObtenerValorCelda(datos[r], c);

                    if (string.IsNullOrEmpty(valActual)) continue;

                    int k = r + 1;
                    while (k < rows)
                    {
                        string valSiguiente = ObtenerValorCelda(datos[k], c);
                        if (valSiguiente == valActual)
                        {
                            spans[r, c]++;
                            spans[k, c] = 0;
                            k++;
                        }
                        else
                        {
                            break;
                        }
                    }
                }
            }

            container.Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.ConstantColumn(80);
                    columns.RelativeColumn();
                    columns.RelativeColumn();
                    columns.RelativeColumn();
                    columns.RelativeColumn();
                    columns.RelativeColumn();
                    columns.RelativeColumn();
                });

                table.Header(header =>
                {
                    EstiloCeldaCabecera(header.Cell()).Text("HORA");
                    EstiloCeldaCabecera(header.Cell()).Text("LUNES");
                    EstiloCeldaCabecera(header.Cell()).Text("MARTES");
                    EstiloCeldaCabecera(header.Cell()).Text("MIÉRCOLES");
                    EstiloCeldaCabecera(header.Cell()).Text("JUEVES");
                    EstiloCeldaCabecera(header.Cell()).Text("VIERNES");
                    EstiloCeldaCabecera(header.Cell()).Text("SÁBADO");
                });

                for (int r = 0; r < rows; r++)
                {
                    EstiloCeldaCuerpo(table.Cell()).Text(datos[r].Hora).Bold();

                    for (int c = 1; c < cols; c++)
                    {
                        int span = spans[r, c];
                        if (span > 0)
                        {
                            string contenido = ObtenerValorCelda(datos[r], c);

                            var celda = table.Cell().RowSpan((uint)span);

                            if (!string.IsNullOrEmpty(contenido))
                            {
                                EstiloCeldaMateria(celda, hexColor).Text(contenido);
                            }
                            else
                            {
                                EstiloCeldaCuerpo(celda).Text("");
                            }
                        }
                    }
                }
            });
        }

        private string ObtenerValorCelda(FilaHorarioGrilla fila, int colIndex)
        {
            switch (colIndex)
            {
                case 1: return fila.Lunes;
                case 2: return fila.Martes;
                case 3: return fila.Miercoles;
                case 4: return fila.Jueves;
                case 5: return fila.Viernes;
                case 6: return fila.Sabado;
                default: return "";
            }
        }

        private IContainer EstiloCeldaMateria(IContainer container, string hexColor)
        {
            return container
                .Border(1)
                .BorderColor(Colors.Black)
                .Background(hexColor)
                .Padding(5)
                .AlignCenter()
                .AlignMiddle()
                .DefaultTextStyle(x => x.FontColor(Colors.Black).Bold());
        }

        private IContainer EstiloCeldaCabecera(IContainer container)
        {
            return container
                .Border(1)
                .BorderColor(Colors.Black)
                .Background(Colors.Grey.Lighten2)
                .Padding(5)
                .AlignCenter()
                .AlignMiddle();
        }

        private IContainer EstiloCeldaCuerpo(IContainer container)
        {
            return container
                .Border(1)
                .BorderColor(Colors.Black)
                .Padding(5)
                .AlignCenter()
                .AlignMiddle();
        }
    }
}