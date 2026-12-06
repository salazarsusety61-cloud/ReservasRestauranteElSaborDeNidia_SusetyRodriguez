
using System;
using System.Linq;
using MySqlConnector;
using RestauranteReservas.Entidades;

namespace RestauranteReservas.Datos;

public static class FacturaDatos
{
    public static Factura? ObtenerPorReservaId(int id)
    {
        using var cn = Conexion.ObtenerConexion();
        cn.Open();

        using var cmd = new MySqlCommand(@"
            SELECT f.*,
                   u.nombre AS cliente,
                   m.numero AS numero_mesa,
                   r.fecha,
                   r.hora_inicio,
                   r.hora_fin
            FROM factura f
            JOIN reserva r ON r.id = f.reserva_id
            JOIN usuario u ON u.id = r.usuario_id
            JOIN mesa m ON m.id = r.mesa_id
            WHERE f.reserva_id = @id
            ORDER BY f.id DESC
            LIMIT 1", cn);

        cmd.Parameters.AddWithValue("@id", id);

        using var r = cmd.ExecuteReader();

        if (!r.Read())
            return null;

        var f = new Factura
        {
            Id = r.GetInt32("id"),
            ReservaId = id,
            FechaEmision = r.GetDateTime("fecha_emision"),
            NombreCliente = r.GetString("cliente"),
            NumeroMesa = r.GetInt32("numero_mesa"),
            FechaReserva = r.GetDateTime("fecha"),
            HoraInicio = r.GetTimeSpan("hora_inicio"),
            HoraFin = r.GetTimeSpan("hora_fin"),
            Subtotal = r.GetDecimal("subtotal"),
            MontoServicio = r.GetDecimal("monto_servicio"),
            MontoIva = r.GetDecimal("monto_iva"),
            Total = r.GetDecimal("total")
        };

        r.Close();

        f.Lineas = DetalleOrdenDatos
            .ListarPorReserva(id)
            .Select(d => new FacturaDetalle
            {
                Descripcion = d.PlatoNombre,
                Cantidad = d.Cantidad,
                PrecioUnitario = d.PrecioUnitario
            }).ToList();

        return f;
    }

    public static ResultadoDatos GuardarOActualizarPorReserva(int id)
    {
        try
        {
            var lineas = DetalleOrdenDatos.ListarPorReserva(id);

            var f = FacturaLogica.CalcularDesdeConfiguracion(
                new Reserva { Id = id },
                lineas.Sum(l => l.Importe)
            );

            return Guardar(f);
        }
        catch (Exception e)
        {
            return new ResultadoDatos
            {
                Exito = false,
                Mensaje = e.Message
            };
        }
    }

    public static ResultadoDatos Guardar(Factura f)
    {
        try
        {
            using var cn = Conexion.ObtenerConexion();
            cn.Open();

            using var tx = cn.BeginTransaction();

            // Obtener el nombre real del cliente.
            using var clienteCmd = new MySqlCommand(@"
                SELECT u.nombre
                FROM reserva r
                JOIN usuario u ON u.id = r.usuario_id
                WHERE r.id = @id
                LIMIT 1", cn, tx);

            clienteCmd.Parameters.AddWithValue(
                "@id", f.ReservaId
            );

            string nombreCliente =
                Convert.ToString(clienteCmd.ExecuteScalar()) ?? "";

            if (string.IsNullOrWhiteSpace(nombreCliente))
            {
                tx.Rollback();

                return new ResultadoDatos
                {
                    Exito = false,
                    Mensaje = "No se encontró el cliente de la reserva."
                };
            }

            f.NombreCliente = nombreCliente;

            // Verificar si ya existe una factura.
            using var find = new MySqlCommand(@"
                SELECT id
                FROM factura
                WHERE reserva_id = @id
                LIMIT 1", cn, tx);

            find.Parameters.AddWithValue("@id", f.ReservaId);

            var existente = find.ExecuteScalar();

            string sql;

            if (existente == null)
            {
                sql = @"
                    INSERT INTO factura
                    (
                        reserva_id,
                        numero,
                        nombre_cliente,
                        fecha_emision,
                        subtotal,
                        monto_servicio,
                        monto_iva,
                        total
                    )
                    VALUES
                    (
                        @id,
                        @numero,
                        @cliente,
                        NOW(),
                        @s,
                        @serv,
                        @iva,
                        @t
                    )";
            }
            else
            {
                sql = @"
                    UPDATE factura
                    SET nombre_cliente = @cliente,
                        subtotal = @s,
                        monto_servicio = @serv,
                        monto_iva = @iva,
                        total = @t
                    WHERE id = @fid";
            }

            using var cmd = new MySqlCommand(sql, cn, tx);

            cmd.Parameters.AddWithValue(
                "@cliente", nombreCliente
            );

            if (existente == null)
            {
                cmd.Parameters.AddWithValue(
                    "@id", f.ReservaId
                );

                using var num = new MySqlCommand(@"
                    SELECT COALESCE(
                        MAX(CAST(numero AS UNSIGNED)), 0
                    ) + 1
                    FROM factura", cn, tx);

                string numeroFactura =
                    Convert.ToInt64(
                        num.ExecuteScalar()
                    ).ToString("D6");

                cmd.Parameters.AddWithValue(
                    "@numero", numeroFactura
                );
            }
            else
            {
                cmd.Parameters.AddWithValue(
                    "@fid", existente
                );
            }

            cmd.Parameters.AddWithValue("@s", f.Subtotal);
            cmd.Parameters.AddWithValue("@serv", f.MontoServicio);
            cmd.Parameters.AddWithValue("@iva", f.MontoIva);
            cmd.Parameters.AddWithValue("@t", f.Total);

            cmd.ExecuteNonQuery();

            int facturaId = existente == null
                ? (int)cmd.LastInsertedId
                : Convert.ToInt32(existente);

            tx.Commit();

            return new ResultadoDatos
            {
                Exito = true,
                IdGenerado = facturaId,
                Mensaje = "Factura guardada correctamente."
            };
        }
        catch (Exception e)
        {
            return new ResultadoDatos
            {
                Exito = false,
                Mensaje = "Error al guardar la factura: " + e.Message
            };
        }
    }
}
