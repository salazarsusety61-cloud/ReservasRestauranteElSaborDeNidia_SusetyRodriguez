using MySqlConnector;
using RestauranteReservas.Entidades;
using System;
using System.Collections.Generic;

namespace RestauranteReservas.Datos
{
    public static class FacturaDatos
    {
        private static void BtnDescargar_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog guardar = new SaveFileDialog();
                guardar.Filter = "Archivo PDF (.pdf)|.pdf";
                guardar.FileName = "Factura.pdf";

                if (guardar.ShowDialog() == DialogResult.OK)
                {
                    using (var writer = new iText.Kernel.Pdf.PdfWriter(guardar.FileName))
                    using (var pdf = new iText.Kernel.Pdf.PdfDocument(writer))
                    using (var documento = new iText.Layout.Document(pdf))
                    {
                        // Título
                        documento.Add(
                            new iText.Layout.Element.Paragraph("FACTURA")
                                .SetTextAlignment(
                                    iText.Layout.Properties.TextAlignment.CENTER)
                                .SetFontSize(22)


                        );

                        documento.Add(
                            new iText.Layout.Element.Paragraph("Restaurante")
                                .SetTextAlignment(
                                    iText.Layout.Properties.TextAlignment.CENTER)
                        );

                        documento.Add(
                            new iText.Layout.Element.Paragraph(
                                "========================================")
                        );

                        // Información de la factura
                        documento.Add(new iText.Layout.Element.Paragraph(
                            "Número: 0001"));

                        documento.Add(new iText.Layout.Element.Paragraph(
                            "Fecha: " + DateTime.Now.ToShortDateString()));

                        documento.Add(new iText.Layout.Element.Paragraph(
                            "Cliente: María López"));

                        documento.Add(new iText.Layout.Element.Paragraph(
                            "\nDetalle de consumo:"));

                        // Tabla de productos
                        var tabla = new iText.Layout.Element.Table(
                            new float[] { 3, 1, 2, 2 })
                            .UseAllAvailableWidth();

                        tabla.AddHeaderCell("Producto");
                        tabla.AddHeaderCell("Cant.");
                        tabla.AddHeaderCell("Precio");
                        tabla.AddHeaderCell("Total");

                        tabla.AddCell("Ensalada César");
                        tabla.AddCell("1");
                        tabla.AddCell("₡8,500.00");
                        tabla.AddCell("₡8,500.00");

                        tabla.AddCell("Refresco");
                        tabla.AddCell("2");
                        tabla.AddCell("₡3,225.00");
                        tabla.AddCell("₡6,450.00");

                        documento.Add(tabla);

                        // Totales
                        documento.Add(new iText.Layout.Element.Paragraph(
                            "\nSubtotal: ₡14,950.00"));

                        documento.Add(new iText.Layout.Element.Paragraph(
                            "IVA (13%): ₡1,943.50"));

                        documento.Add(
                            new iText.Layout.Element.Paragraph(
                                "TOTAL: ₡16,893.50")
                                .SetFontSize(14)
                        );

                        // Mensaje final
                        documento.Add(
                            new iText.Layout.Element.Paragraph(
                                "\n¡Gracias por su preferencia!")
                                .SetTextAlignment(
                                    iText.Layout.Properties.TextAlignment.CENTER)
                        );
                    }

                    MessageBox.Show(
                        "Factura generada correctamente en:\n" + guardar.FileName,
                        "PDF Generado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al generar el PDF: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        public static Factura? ObtenerPorReservaId(int reservaId)
        {
            try
            {
                using (var cn = Conexion.ObtenerConexion())
                {
                    cn.Open();
                    const string sql = @"
                        SELECT id, reserva_id, fecha_emision, nombre_cliente, numero_mesa,
                               fecha_reserva, hora_inicio, hora_fin, subtotal, total
                        FROM factura
                        WHERE reserva_id = @reservaId
                        LIMIT 1;";

                    using (var cmd = new MySqlCommand(sql, cn))
                    {
                        cmd.Parameters.AddWithValue("@reservaId", reservaId);
                        using (var lector = cmd.ExecuteReader())
                        {
                            if (lector.Read())
                            {
                                return new Factura
                                {
                                    Id = lector.GetInt32("id"),
                                    ReservaId = lector.GetInt32("reserva_id"),
                                    FechaEmision = lector.GetDateTime("fecha_emision"),
                                    NombreCliente = lector.GetString("nombre_cliente"),
                                    NumeroMesa = lector.GetInt32("numero_mesa"),
                                    FechaReserva = lector.GetDateTime("fecha_reserva"),
                                    HoraInicio = lector.GetTimeSpan("hora_inicio"),
                                    HoraFin = lector.GetTimeSpan("hora_fin"),
                                    Subtotal = lector.GetDecimal("subtotal"),
                                    Total = lector.GetDecimal("total")
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al obtener factura: " + ex.Message);
            }
            return null;
        }

        internal static object GuardarOActualizarPorReserva(int reservaId)
        {
            throw new NotImplementedException();
        }
    } 
} 
