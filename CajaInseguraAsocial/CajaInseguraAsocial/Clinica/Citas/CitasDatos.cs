using MySqlConnector;

namespace CajaInseguraAsocial.ConexionBd
{
    public class CitasDatos
    {
        public readonly ConexionBd conexion;

        public CitasDatos(ConexionBd conexion)
        {
            this.conexion = conexion;
        }

        public List<CitasApi> Listar()
        {
            var lista = new List<CitasApi>();
            using var cn = conexion.Conectar();
            using var cmd = new MySqlCommand("SELECT * FROM empleados ORDER BY Apellido, Nombre", cn);
            using var dr = cmd.ExecuteReader();
            while (dr.Read()) lista.Add(Leer(dr));
            return lista;
        }

        public CitasApi? Obtener(int id)
        {
            using var cn = conexion.Conectar();
            using var cmd = new MySqlCommand("SELECT * FROM citas WHERE IdCita=@id", cn);
            cmd.Parameters.AddWithValue("@id", id);
            using var dr = cmd.ExecuteReader();
            return dr.Read() ? Leer(dr) : null;
        }

        public int Guardar(CitasApi c)
        {
            using var cn = conexion.Conectar();
            using var cmd = new MySqlCommand(@"INSERT INTO citas (IdCitas, IdPaciente, IdMedico, FechaHora, Motivo, Estado,
                IdUsuarioRegistro, FechaRegistro) VALUES(@", cn);
            Parametros(cmd, c);
            cmd.ExecuteNonQuery();
            return (int)cmd.LastInsertedId;
        }

        public void Actualizar(int id, CitasApi c)
        {
            using var cn = conexion.Conectar();
            using var cmd = new MySqlCommand(@"UPDATE citas SET IdPaciente=@paciente, IdMedico=@medico,
                FechaHora=@fecha, Motivo=@motivo, Estado=@estado WHERE IdCita=@id", cn);
            Parametros(cmd, c);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public void Cancelar(int id)
        {
            using var cn = conexion.Conectar();
            using var cmd = new MySqlCommand("UPDATE citas SET Estado='Cancelada' WHERE IdCita=@id", cn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        private static void Parametros(MySqlCommand cmd, CitasApi c) {
            cmd.Parameters.AddWithValue("@paciente", c.IdPaciente);
            cmd.Parameters.AddWithValue("@medico", c.IdMedico);
            cmd.Parameters.AddWithValue("@fecha", c.FechaHora);
            cmd.Parameters.AddWithValue("@motivo", c.Motivo);
            cmd.Parameters.AddWithValue("@estado", c.Estado);
        }

        private static CitasApi Leer(MySqlDataReader dr) => new CitasApi{ 
            IdCita = dr.GetInt32("IdCita"),
            IdPaciente = dr.GetInt32("IdPaciente"),
            IdMedico = dr.GetInt32("IdMedico"),
            FechaHora = dr.GetDateTime("FechaHora"),
            Motivo = dr.GetString("Motivo"),
            Estado = dr.GetString("Estado"),
            IdUsuarioRegistro = dr.GetInt32("IdUsuarioRegistro"),
            FechaRegistro = dr.GetDateTime("FechaRegistro")
        };
    }
}