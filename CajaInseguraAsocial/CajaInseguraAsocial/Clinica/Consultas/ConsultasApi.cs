namespace CajaInseguraAsocial.Clinica.Consultas
{
    public class ConsultasApi
    {
        public int IdConsulta { get; set; }
        public int? IdCita { get; set; }
        public int IdPaciente { get; set; }
        public int IdMedico { get; set; }
        public DateTime? Fecha { get; set; }
        public string? Sintomas { get; set; }
        public string? Diagnostico { get; set; }
        public string? Tratamiento { get; set; }
        public string? Observaciones { get; set; }
    }
}
