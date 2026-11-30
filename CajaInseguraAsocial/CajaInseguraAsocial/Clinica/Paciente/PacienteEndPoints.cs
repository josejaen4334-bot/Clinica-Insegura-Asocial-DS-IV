using CajaInseguraAsocial.ConexionBd;
using MySqlConnector;

namespace CajaInseguraAsocial
{
    public static class PacienteEndpoints
    {
        public static void MapPacientes(this WebApplication app)
        {
            var grupo = app.MapGroup("/api/pacientes");

            grupo.MapGet("/", (PacienteDatos datos) => datos.Listar());

            grupo.MapGet("/{id:int}", (int id, PacienteDatos datos) =>
                datos.Obtener(id) is PacienteApi p ? Results.Ok(p) : Results.NotFound());

            grupo.MapPost("/", (PacienteApi p, PacienteDatos datos) =>
            {
                try
                {
                    p.IdPaciente = datos.Guardar(p);
                    return Results.Created($"/api/pacientes/{p.IdPaciente}", p);
                }
                catch (MySqlException)
                {
                    return Results.BadRequest("No se pudo guardar. Revise los datos o si la cédula ya existe.");
                }
            });

            grupo.MapPut("/{id:int}", (int id, PacienteApi p, PacienteDatos datos) =>
            {
                if (datos.Obtener(id) is null) return Results.NotFound();
                try
                {
                    datos.Actualizar(id, p);
                    return Results.NoContent();
                }
                catch (MySqlException)
                {
                    return Results.BadRequest("No se pudo actualizar. Revise los datos.");
                }
            });

            grupo.MapDelete("/{id:int}", (int id, PacienteDatos datos) =>
            {
                if (datos.Obtener(id) is null) return Results.NotFound();
                datos.Desactivar(id);
                return Results.NoContent();
            });
        }
    }
}