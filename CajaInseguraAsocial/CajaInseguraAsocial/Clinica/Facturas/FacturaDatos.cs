using CajaInseguraAsocial.Clinica.Facturas;
using MySqlConnector;
namespace CajaInseguraAsocial.ConexionBd
{
    public class FacturaDatos
    {
        private readonly ConexionBd conexion;

        public FacturaDatos(ConexionBd conexion)
        {
            this.conexion = conexion;
        }

        public List<FacturasApi> Listar()
        {
            var lista = new List<FacturasApi>();
            using var cn = conexion.Conectar();
            using var cmd = new MySqlCommand("SELECT * FROM vw_Facturas ORDER BY Fecha DESC", cn);
            using var dr = cmd.ExecuteReader();
            while (dr.Read()) lista.Add(Leer(dr));
            return lista;
        }

        public FacturasApi? Obtener(int id)
        {
            using var cn = conexion.Conectar();
            FacturasApi? f;
            using (var cmd = new MySqlCommand("SELECT * FROM vw_Facturas WHERE IdFactura=@id", cn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                using var dr = cmd.ExecuteReader();
                f = dr.Read() ? Leer(dr) : null;
            }
            if (f == null) return null;

            using var cmd2 = new MySqlCommand(@"SELECT IdDetalle, Concepto, IdConsulta, IdHospitalizacion,
                Cantidad, PrecioUnitario, Importe FROM detallefactura WHERE IdFactura=@id", cn);
            cmd2.Parameters.AddWithValue("@id", id);
            using var dr2 = cmd2.ExecuteReader();
            while (dr2.Read())
                f.Detalles.Add(new DetalleFacturaApi
                {
                    IdDetalle = dr2.GetInt32("IdDetalle"),
                    Concepto = dr2.GetString("Concepto"),
                    IdConsulta = dr2["IdConsulta"] as int?,
                    IdHospitalizacion = dr2["IdHospitalizacion"] as int?,
                    Cantidad = dr2.GetInt32("Cantidad"),
                    PrecioUnitario = dr2.GetDecimal("PrecioUnitario"),
                    Importe = dr2.GetDecimal("Importe")
                });
            return f;
        }

        // Guarda la factura y sus líneas en una sola transacción
        public int Guardar(FacturasApi f)
        {
            using var cn = conexion.Conectar();
            using var tx = cn.BeginTransaction();
            try
            {
                int idFactura;
                using (var cmd = new MySqlCommand(@"INSERT INTO facturas
                    (IdPaciente, PorcentajeITBMS, Estado, MetodoPago, IdUsuario)
                    VALUES (@paciente, @itbms, @estado, @metodo, @usuario)", cn, tx))
                {
                    cmd.Parameters.AddWithValue("@paciente", f.IdPaciente);
                    cmd.Parameters.AddWithValue("@itbms", f.PorcentajeITBMS);
                    cmd.Parameters.AddWithValue("@estado", f.Estado);
                    cmd.Parameters.AddWithValue("@metodo", string.IsNullOrWhiteSpace(f.MetodoPago) ? null : f.MetodoPago);
                    cmd.Parameters.AddWithValue("@usuario", f.IdUsuario);
                    cmd.ExecuteNonQuery();
                    idFactura = (int)cmd.LastInsertedId;
                }

                foreach (var d in f.Detalles)
                {
                    using var cmd = new MySqlCommand(@"INSERT INTO detallefactura
                        (IdFactura, Concepto, IdConsulta, IdHospitalizacion, Cantidad, PrecioUnitario)
                        VALUES (@factura, @concepto, @consulta, @hospitalizacion, @cantidad, @precio)", cn, tx);
                    cmd.Parameters.AddWithValue("@factura", idFactura);
                    cmd.Parameters.AddWithValue("@concepto", d.Concepto);
                    cmd.Parameters.AddWithValue("@consulta", d.IdConsulta);
                    cmd.Parameters.AddWithValue("@hospitalizacion", d.IdHospitalizacion);
                    cmd.Parameters.AddWithValue("@cantidad", d.Cantidad);
                    cmd.Parameters.AddWithValue("@precio", d.PrecioUnitario);
                    cmd.ExecuteNonQuery();
                }

                tx.Commit();
                return idFactura;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        // Solo cambia el estado, método de pago e ITBMS
        public void Actualizar(int id, FacturasApi f)
        {
            using var cn = conexion.Conectar();
            using var cmd = new MySqlCommand(@"UPDATE facturas SET PorcentajeITBMS=@itbms,
                Estado=@estado, MetodoPago=@metodo WHERE IdFactura=@id", cn);
            cmd.Parameters.AddWithValue("@itbms", f.PorcentajeITBMS);
            cmd.Parameters.AddWithValue("@estado", f.Estado);
            cmd.Parameters.AddWithValue("@metodo", string.IsNullOrWhiteSpace(f.MetodoPago) ? null : f.MetodoPago);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public void Anular(int id)
        {
            using var cn = conexion.Conectar();
            using var cmd = new MySqlCommand("UPDATE facturas SET Estado='Anulada' WHERE IdFactura=@id", cn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        private static FacturasApi Leer(MySqlDataReader dr) => new FacturasApi
        {
            IdFactura = dr.GetInt32("IdFactura"),
            NumeroFactura = dr.GetString("NumeroFactura"),
            Fecha = dr.GetDateTime("Fecha"),
            IdPaciente = dr.GetInt32("IdPaciente"),
            Paciente = dr.GetString("Paciente"),
            Subtotal = dr.GetDecimal("Subtotal"),
            PorcentajeITBMS = dr.GetDecimal("PorcentajeITBMS"),
            ITBMS = dr.GetDecimal("ITBMS"),
            Total = dr.GetDecimal("Total"),
            Estado = dr.GetString("Estado"),
            MetodoPago = dr["MetodoPago"] as string,
            EmitidaPor = dr.GetString("EmitidaPor")
        };
    }
}