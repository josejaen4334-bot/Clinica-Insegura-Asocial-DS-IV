namespace CajaInseguraAsocial.Clinica.Facturas
{
    public class DetalleFacturaApi
    {
        public int IdDetalle { get; set; }
        public string Concepto { get; set; } = "";
        public int? IdConsulta { get; set; }
        public int? IdHospitalizacion { get; set; }
        public int Cantidad { get; set; } = 1;
        public decimal PrecioUnitario { get; set; }
        public decimal Importe { get; set; }          // lo calcula la base
    }

    public class FacturasApi
    {
        public int IdFactura { get; set; }
        public string? NumeroFactura { get; set; }    // solo lectura
        public DateTime? Fecha { get; set; }
        public int IdPaciente { get; set; }
        public string? Paciente { get; set; }         // solo lectura
        public decimal Subtotal { get; set; }         // solo lectura
        public decimal PorcentajeITBMS { get; set; }
        public decimal ITBMS { get; set; }            // solo lectura
        public decimal Total { get; set; }            // solo lectura
        public string Estado { get; set; } = "Pendiente";
        public string? MetodoPago { get; set; }
        public string? EmitidaPor { get; set; }       // solo lectura
        public int IdUsuario { get; set; }            // quién emite (solo al crear)
        public List<DetalleFacturaApi> Detalles { get; set; } = new(); 
    }
}
