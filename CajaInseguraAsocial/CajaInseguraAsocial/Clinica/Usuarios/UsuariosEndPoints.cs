using CajaInseguraAsocial.Clinica.Usuarios;
using CajaInseguraAsocial.ConexionBd;
using MySqlConnector;

namespace CajaInseguraAsocial
{
    public static class UsuariosEndPoints
    {
        public static void MapUsuarios(this WebApplication app)
        {
            var grupo = app.MapGroup("/api/usuarios");

            grupo.MapGet("/", (UsuariosDatos datos) => datos.Listar());

            grupo.MapGet("/{id:int}", (int id, UsuariosDatos datos) =>
                datos.Obtener(id) is UsuariosApi u ? Results.Ok(u) : Results.NotFound());

            grupo.MapPost("/", (UsuarioGuardarApi u, UsuariosDatos datos) =>
            {
                if (Validar(u) is string error) return Results.BadRequest(error);
                if (string.IsNullOrWhiteSpace(u.Contrasena) || u.Contrasena.Length < 6)
                    return Results.BadRequest("La contraseña debe tener al menos 6 caracteres.");
                try
                {
                    int id = datos.Guardar(u);
                    return Results.Created($"/api/usuarios/{id}", datos.Obtener(id));
                }
                catch (MySqlException ex) { return Error(ex); }
            });

            grupo.MapPut("/{id:int}", (int id, UsuarioGuardarApi u, UsuariosDatos datos) =>
            {
                if (datos.Obtener(id) is null) return Results.NotFound();
                if (Validar(u) is string error) return Results.BadRequest(error);
                try
                {
                    datos.Actualizar(id, u);
                    return Results.NoContent();
                }
                catch (MySqlException ex) { return Error(ex); }
            });

            grupo.MapPut("/{id:int}/contrasena", (int id, CambiarContrasenaApi c, UsuariosDatos datos) =>
            {
                if (datos.Obtener(id) is null) return Results.NotFound();
                if (string.IsNullOrWhiteSpace(c.Contrasena) || c.Contrasena.Length < 6)
                    return Results.BadRequest("La contraseña debe tener al menos 6 caracteres.");
                datos.CambiarContrasena(id, c.Contrasena);
                return Results.NoContent();
            });

            grupo.MapDelete("/{id:int}", (int id, UsuariosDatos datos) =>
            {
                if (datos.Obtener(id) is null) return Results.NotFound();
                datos.Desactivar(id);
                return Results.NoContent();
            });
        }

        private static string? Validar(UsuarioGuardarApi u)
        {
            if (string.IsNullOrWhiteSpace(u.NombreUsuario) || u.NombreUsuario.Length > 30)
                return "El nombre de usuario es obligatorio (máximo 30 caracteres).";
            if (u.IdRol <= 0) return "Indique el rol.";
            int vinculos = (u.IdMedico.HasValue ? 1 : 0) + (u.IdEmpleado.HasValue ? 1 : 0) + (u.IdPaciente.HasValue ? 1 : 0);
            if (vinculos > 1) return "Un usuario solo puede estar vinculado a una persona.";
            return null;
        }

        private static IResult Error(MySqlException ex) =>
            ex.ErrorCode == MySqlErrorCode.DuplicateKeyEntry
                ? Results.BadRequest("Ese nombre de usuario ya existe.")
                : Results.BadRequest("No se pudo guardar. Revise el rol y la persona vinculada.");
    }
}