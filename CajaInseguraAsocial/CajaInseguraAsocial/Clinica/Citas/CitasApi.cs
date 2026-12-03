namespace CajaInseguraAsocial
{
    public class CitasApi
    {
        public int IdCita { get; set; }
        public int IdPaciente { get; set; }
        public int IdMedico { get; set; }
        public DateTime FechaHora { get; set; }
        public string Motivo { get; set; } = "";
        public string Estado { get; set; } = "Programada";
        public int IdUsuarioRegistro { get; set; }
        public DateTime? FechaRegistro { get; set; }
    }
}