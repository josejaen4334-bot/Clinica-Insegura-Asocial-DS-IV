namespace CajaInseguraAsocial
{
    public class PacienteApi
    {
        public int IdPaciente { get; set; }
        public string Cedula { get; set; } = "";
        public string Nombre { get; set; } = "";
        public string Apellido { get; set; } = "";
        public string Genero { get; set; } = "M";
        public DateTime FechaNacimiento { get; set; }
        public string? Telefono { get; set; }
        public string? Correo { get; set; }
        public string? Direccion { get; set; }
        public string? TipoSangre { get; set; }
    }
}