namespace CajaInseguraAsocial.Clinica.Usuarios
{
    public class UsuariosApi
    {
        public int IdUsuario { get; set; }
        public string NombreUsuario { get; set; } = "";
        public int IdRol { get; set; }
        public string? Rol { get; set; }
        public string? PersonaVinculada { get; set; }
        public int? IdMedico { get; set; }
        public int? IdEmpleado { get; set; }
        public int? IdPaciente { get; set; }
        public string? Estado { get; set; }
        public DateTime? FechaCreacion { get; set; }
        public DateTime? UltimoAcceso { get; set; }
    }

    public class UsuarioGuardarApi
    {
        public string NombreUsuario { get; set; } = "";
        public string? Contrasena { get; set; }       // solo se usa al crear
        public int IdRol { get; set; }
        public int? IdMedico { get; set; }
        public int? IdEmpleado { get; set; }
        public int? IdPaciente { get; set; }
        public bool Activo { get; set; } = true;
    }

    public class CambiarContrasenaApi
    {
        public string Contrasena { get; set; } = "";
    }
}
