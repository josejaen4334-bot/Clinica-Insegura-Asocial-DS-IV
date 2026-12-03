using CajaInseguraAsocial.ConexionBd;
using MySqlConnector;
namespace CajaInseguraAsocial.Clinica.Facturas
{
    public static class FacturaEndpoints
    {
        private static readonly string[] Estados = { "Pendiente", "Pagada", "Anulada" };
        private static readonly string[] Metodos = { "Efectivo", "Tarjeta", "Transferencia", "Yappy", "Seguro" };

        public static void MapFacturas(this WebApplication app)
        {
            var grupo = app.MapGroup("/api/facturas");

            grupo.MapGet("/", (FacturaDatos datos) => datos.Listar());

            grupo.MapGet("/{id:int}", (int id, FacturaDatos datos) =>
                datos.Obtener(id) is FacturasApi f ? Results.Ok(f) : Results.NotFound());

            grupo.MapPost("/", (FacturasApi f, FacturaDatos datos) =>
            {
                if (Validar(f) is string error) return Results.BadRequest(error);
                if (f.Detalles.Count == 0) return Results.BadRequest("La factura necesita al menos una línea.");
                if (f.Detalles.Any(d => string.IsNullOrWhiteSpace(d.Concepto) || d.Cantidad <= 0 || d.PrecioUnitario < 0))
                    return Results.BadRequest("Cada línea necesita concepto, cantidad mayor que 0 y precio no negativo.");
                try
                {
                    f.IdFactura = datos.Guardar(f);
                    return Results.Created($"/api/facturas/{f.IdFactura}", datos.Obtener(f.IdFactura));
                }
                catch (MySqlException)
                {
                    return Results.BadRequest("No se pudo guardar. Revise paciente, usuario, consultas y hospitalizaciones.");
                }
            });

            grupo.MapPut("/{id:int}", (int id, FacturasApi f, FacturaDatos datos) =>
            {
                if (datos.Obtener(id) is null) return Results.NotFound();
                if (Validar(f) is string error) return Results.BadRequest(error);
                try
                {
                    datos.Actualizar(id, f);
                    return Results.NoContent();
                }
                catch (MySqlException)
                {
                    return Results.BadRequest("No se pudo actualizar.");
                }
            });

            grupo.MapDelete("/{id:int}", (int id, FacturaDatos datos) =>
            {
                if (datos.Obtener(id) is null) return Results.NotFound();
                datos.Anular(id);
                return Results.NoContent();
            });
        }

        private static string? Validar(FacturasApi f)
        {
            if (!Estados.Contains(f.Estado)) return "Estado no válido.";
            if (!string.IsNullOrWhiteSpace(f.MetodoPago) && !Metodos.Contains(f.MetodoPago))
                return "Método de pago no válido.";
            if (f.Estado == "Pagada" && string.IsNullOrWhiteSpace(f.MetodoPago))
                return "Una factura pagada necesita método de pago.";
            if (f.PorcentajeITBMS < 0 || f.PorcentajeITBMS > 100) return "El ITBMS debe estar entre 0 y 100.";
            return null;
        }
    }
}
