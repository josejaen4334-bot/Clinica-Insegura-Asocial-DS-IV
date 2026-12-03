using CajaInseguraAsocial.ConexionBd;
using MySqlConnector;

namespace CajaInseguraAsocial.Clinica.Citas_
{
    public static class CitasEndpoints
    {
        public static void MapCitas(this WebApplication app)
        {
            var grupo = app.MapGroup("/api/citas");

            grupo.MapGet("/", (CitasDatos datos) => datos.Listar());

            grupo.MapGet("/{id:int}", (int id, CitasDatos datos) =>
                datos.Obtener(id) is CitasApi c ? Results.Ok(c) : Results.NotFound());

            grupo.MapPost("/", (CitasApi c, CitasDatos datos) =>
            {
                if (Validar(c) is string error) return Results.BadRequest(error);
                try
                {
                    c.IdCita = datos.Guardar(c);
                    return Results.Created($"/api/citas/{c.IdCita}", c);
                }
                catch (MySqlException ex) { return Error(ex); }
            });

            grupo.MapPut("/{id:int}", (int id, CitasApi c, CitasDatos datos) =>
            {
                if (datos.Obtener(id) is null) return Results.NotFound();
                if (Validar(c) is string error) return Results.BadRequest(error);
                try
                {
                    datos.Actualizar(id, c);
                    return Results.NoContent();
                }
                catch (MySqlException ex) { return Error(ex); }
            });

            grupo.MapDelete("/{id:int}", (int id, CitasDatos datos) =>
            {
                if (datos.Obtener(id) is null) return Results.NotFound();
                datos.Cancelar(id);
                return Results.NoContent();
            });
        }

        private static string? Validar(CitasApi c)
        {
            if (string.IsNullOrWhiteSpace(c.Motivo)) return "El motivo es obligatorio.";
            if (c.Estado is not ("Programada" or "Atendida" or "Cancelada" or "No asistió"))
                return "Estado no válido.";
            return null;
        }

        private static IResult Error(MySqlException ex) =>
            ex.ErrorCode == MySqlErrorCode.DuplicateKeyEntry
                ? Results.BadRequest("El médico ya tiene una cita a esa hora.")
                : Results.BadRequest("No se pudo guardar. Revise paciente, médico y usuario.");
    }
}
