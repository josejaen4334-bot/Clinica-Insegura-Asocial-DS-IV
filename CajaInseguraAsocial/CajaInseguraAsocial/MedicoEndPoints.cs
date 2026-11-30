namespace CajaInseguraAsocial
{
    public static class MedicoEndpoints
    {
        public static void MapMedicos(this WebApplication app)
        {
            var grupo = app.MapGroup("/api/medicos");

            grupo.MapGet("/", (MedicoDatos datos) => datos.Listar());

            grupo.MapGet("/{id:int}", (int id, MedicoDatos datos) =>
                datos.Obtener(id) is MedicosApi m ? Results.Ok(m) : Results.NotFound());

            grupo.MapPost("/", (MedicosApi m, MedicoDatos datos) =>
            {
                m.IdMedico = datos.Guardar(m);
                return Results.Created($"/api/medicos/{m.IdMedico}", m);
            });

            grupo.MapPut("/{id:int}", (int id, MedicosApi m, MedicoDatos datos) =>
            {
                if (datos.Obtener(id) is null) return Results.NotFound();
                datos.Actualizar(id, m);
                return Results.NoContent();
            });

            grupo.MapDelete("/{id:int}", (int id, MedicoDatos datos) =>
            {
                if (datos.Obtener(id) is null) return Results.NotFound();
                datos.Desactivar(id);
                return Results.NoContent();
            });
        }
    }
}