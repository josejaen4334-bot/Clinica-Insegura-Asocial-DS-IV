namespace CajaInseguraAsocial.Clinica.Medico
{
    public class MedicosApi{
        public int IdMedico { get; set; }
        public string Cedula { get; set; } = "";
        public string Nombre { get; set; } = "";
        public string Apellido { get; set; } = "";
        public string Genero { get; set; } = "M";   // "M" o "F"
        public DateTime FechaContratacion { get; set; }
        public string? Telefono { get; set; }
        public string? Correo { get; set; }
        public string Licencia { get; set; } = "";
        public int IdEspecialidad { get; set; }
        public string Estado { get; set; } = "Activo";
    }
}