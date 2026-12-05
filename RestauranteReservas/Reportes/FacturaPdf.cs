using System;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using RestauranteReservas.Entidades;
using RestauranteReservas.Logica;

namespace RestauranteReservas.Reportes
{
    public static class FacturaPdf
    {
        public static void Generar(Factura factura, string rutaArchivo)
        {
            if (factura == null)
                throw new ArgumentNullException(nameof(factura));
            if (string.IsNullOrWhiteSpace(rutaArchivo))
                throw new ArgumentException("La ruta de destino no es válida.", nameof(rutaArchivo));

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.Letter);
                    page.Margin(36);
                    page.DefaultTextStyle(x => x.FontSize(10).FontColor(Colors.Grey.Darken4));

                    page.Header().Column(col =>
                    {
                        col.Item().Text(factura.NombreRestaurante)
                            .FontSize(18).Bold().FontColor(Colors.Blue.Darken3);
                        col.Item().Text($"Factura N.º {factura.Numero:D4} — Emitida: {factura.FechaEmision:dd/MM/yyyy HH:mm}")
                            .FontSize(9.5f).FontColor(Colors.Grey.Darken1);
                        col.Item().PaddingTop(6).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
                    });

                    page.Content().PaddingVertical(14).Column(col =>
                    {
                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text($"Cliente: {factura.NombreCliente}").SemiBold();
                                c.Item().Text($"Mesa: #{factura.NumeroMesa}");
                            });
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text($"Fecha de reserva: {factura.FechaReserva:dd/MM/yyyy}");
                                c.Item().Text($"Horario: {factura.HoraInicio:hh\\:mm} - {factura.HoraFin:hh\\:mm}");
                            });
                        });

                        col.Item().PaddingTop(14).Table(table =>
                        {
                            table.ColumnsDefinition(cols =>
                            {
                                cols.RelativeColumn(4);
                                cols.ConstantColumn(60);
                                cols.ConstantColumn(105);
                                cols.ConstantColumn(110);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Background(Colors.Blue.Darken3).Padding(6).Text("Descripción").FontColor(Colors.White).Bold();
                                header.Cell().Background(Colors.Blue.Darken3).Padding(6).AlignRight().Text("Cant.").FontColor(Colors.White).Bold();
                                header.Cell().Background(Colors.Blue.Darken3).Padding(6).AlignRight().Text("P. Unitario").FontColor(Colors.White).Bold();
                                header.Cell().Background(Colors.Blue.Darken3).Padding(6).AlignRight().Text("Subtotal").FontColor(Colors.White).Bold();
                            });

                            foreach (var linea in factura.Lineas)
                            {
                                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(6).Text(linea.Descripcion);
                                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(6).AlignRight().Text(linea.Cantidad.ToString());
                                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(6).AlignRight().Text(FacturaLogica.FormatearColones(linea.PrecioUnitario));
                                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(6).AlignRight().Text(FacturaLogica.FormatearColones(linea.Subtotal));
                            }
                        });

                        col.Item().PaddingTop(14).AlignRight().Width(260).Column(tot =>
                        {
                            tot.Item().Row(r =>
                            {
                                r.RelativeItem().Text("Subtotal:");
                                r.AutoItem().Text(FacturaLogica.FormatearColones(factura.Subtotal));
                            });
                            tot.Item().Row(r =>
                            {
                                r.RelativeItem().Text($"Servicio ({factura.PorcentajeServicio:0.##}%):");
                                r.AutoItem().Text(FacturaLogica.FormatearColones(factura.MontoServicio));
                            });
                            tot.Item().Row(r =>
                            {
                                r.RelativeItem().Text($"IVA ({factura.PorcentajeIva:0.##}%):");
                                r.AutoItem().Text(FacturaLogica.FormatearColones(factura.MontoIva));
                            });
                            tot.Item().PaddingTop(4).LineHorizontal(1).LineColor(Colors.Grey.Darken1);
                            tot.Item().PaddingTop(4).Row(r =>
                            {
                                r.RelativeItem().Text("Total a pagar:").Bold().FontSize(12);
                                r.AutoItem().Text(FacturaLogica.FormatearColones(factura.Total)).Bold().FontSize(12);
                            });
                        });
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Página ");
                        x.CurrentPageNumber();
                        x.Span(" de ");
                        x.TotalPages();
                    }
                    );
                }
                );
            }).GeneratePdf(rutaArchivo);
        }
    }
}