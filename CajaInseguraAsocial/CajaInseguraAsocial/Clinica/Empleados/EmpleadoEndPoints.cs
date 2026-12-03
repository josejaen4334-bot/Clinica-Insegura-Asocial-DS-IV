using CajaInseguraAsocial.ConexionBd;
using CajaInseguraAsocial.Clinica.Empleados;
using MySqlConnector;
using System.Text.RegularExpressions;
using System.Diagnostics.CodeAnalysis;

namespace CajaInseguraAsocial
{
    public static class EmpleadoEndpoints
    {
        public static void MapEmpleados(this WebApplication app)
        {
            var grupo = app.MapGroup("/api/empleados");

            grupo.MapGet("/", (EmpleadoDatos datos) => datos.Listar());

            grupo.MapGet("/{id:int}", (int id, EmpleadoDatos datos) => datos.Obtener(id) is EmpleadoApi p ? Results.Ok(p) : Results.NotFound());

            grupo.MapPost("/", (EmpleadoApi e, EmpleadoDatos datos) =>
            {
                try
                {
                    e.IdEmpleado = datos.Guardar(e);
                }
                catch (MySqlException)
                {
                    return Results.BadRequest("No se pudo guardar. Revise los datos.");
                }
            });

            grupo.MapPut("/{id:int}", (int id, EmpleadoApi e, EmpleadoDatos datos) =>
            {
                if (datos.Obtener(id) is null) return Results.NotFound();
                try
                {
                    datos.Actualizar(id, e);
                    return Results.NoContent();
                }
                catch (MySqlException)
                {
                    return Results.BadRequest("No se pudo actualizar, verifique los datos");
                }
            });

            grupo.MapDelete("/{id:int}", (int id, EmpleadoDatos datos) =>
            {
                if (datos.Obtener(id) is null) return Results.NotFound();
                datos.Desactivar(id);
                return Results.NoContent();
            });
        }
    }
}