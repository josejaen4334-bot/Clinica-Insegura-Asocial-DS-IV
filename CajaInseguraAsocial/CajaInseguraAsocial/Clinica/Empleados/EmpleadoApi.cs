namespace CajaInseguraAsocial.Clinica.Empleados
{
    public class EmpleadoApi
    {
        public int IdEmpleado { get; set; }
        public string Cedula { get; set; } = "";
        public string Nombre { get; set; } = "";
        public string Apellido { get; set; } = "";
        public string Genero { get; set; } = "M";
        public DateTime FechaContratacion { get; set; }
        public string? Telefono { get; set; } = "";
        public string? Correo { get; set; } = "";
        public int IdCargo { get; set; }
        public string Estado { get; set; } = "Activo";
    }
}
