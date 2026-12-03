using CajaInseguraAsocial.ConexionBd;
using MySqlConnector;
namespace CajaInseguraAsocial.Clinica.Consultas
{
    public static class ConsultasEndpoints
    {
        public static void MapConsultas(this WebApplication app)
        {
            var grupo = app.MapGroup("/api/consultas");

            grupo.MapGet("/", (ConsultasDatos datos) => datos.Listar());

            grupo.MapGet("/{id:int}", (int id, ConsultasDatos datos) =>
                datos.Obtener(id) is ConsultasApi c ? Results.Ok(c) : Results.NotFound());

            grupo.MapPost("/", (ConsultasApi c, ConsultasDatos datos) =>
            {
                if (string.IsNullOrWhiteSpace(c.Diagnostico))
                    return Results.BadRequest("El diagnóstico es obligatorio.");
                try
                {
                    c.IdConsulta = datos.Guardar(c);
                    return Results.Created($"/api/consultas/{c.IdConsulta}", c);
                }
                catch (MySqlException ex)
                {
                    return Results.BadRequest(ex.ErrorCode == MySqlErrorCode.DuplicateKeyEntry
                        ? "Esa cita ya tiene una consulta."
                        : "No se pudo guardar. Revise paciente, médico y cita.");
                }
            });

            grupo.MapPut("/{id:int}", (int id, ConsultasApi c, ConsultasDatos datos) =>
            {
                if (datos.Obtener(id) is null) return Results.NotFound();
                if (string.IsNullOrWhiteSpace(c.Diagnostico))
                    return Results.BadRequest("El diagnóstico es obligatorio.");
                datos.Actualizar(id, c);
                return Results.NoContent();
            });

            grupo.MapDelete("/{id:int}", (int id, ConsultasDatos datos) =>
            {
                if (datos.Obtener(id) is null) return Results.NotFound();
                try
                {
                    datos.Eliminar(id);
                    return Results.NoContent();
                }
                catch (MySqlException)
                {
                    return Results.BadRequest("No se puede eliminar: la consulta está en una factura.");
                }
            });
        }
    }
}
