using CajaInseguraAsocial.Clinica.Consultas;
using MySqlConnector;
namespace CajaInseguraAsocial.ConexionBd
{
    public class ConsultasDatos
    {
        private readonly ConexionBd conexion;

        public ConsultasDatos(ConexionBd conexion)
        {
            this.conexion = conexion;
        }

        public List<ConsultasApi> Listar()
        {
            var lista = new List<ConsultasApi>();
            using var cn = conexion.Conectar();
            using var cmd = new MySqlCommand("SELECT * FROM consultas ORDER BY Fecha DESC", cn);
            using var dr = cmd.ExecuteReader();
            while (dr.Read()) lista.Add(Leer(dr));
            return lista;
        }

        public ConsultasApi? Obtener(int id)
        {
            using var cn = conexion.Conectar();
            using var cmd = new MySqlCommand("SELECT * FROM consultas WHERE IdConsulta=@id", cn);
            cmd.Parameters.AddWithValue("@id", id);
            using var dr = cmd.ExecuteReader();
            return dr.Read() ? Leer(dr) : null;
        }

        public int Guardar(ConsultasApi c)
        {
            using var cn = conexion.Conectar();
            using var cmd = new MySqlCommand(@"INSERT INTO consultas
                (IdCita, IdPaciente, IdMedico, Fecha, Sintomas, Diagnostico, Tratamiento, Observaciones)
                VALUES (@cita, @paciente, @medico, @fecha, @sintomas, @diagnostico, @tratamiento, @observaciones)", cn);
            cmd.Parameters.AddWithValue("@cita", c.IdCita);
            cmd.Parameters.AddWithValue("@paciente", c.IdPaciente);
            cmd.Parameters.AddWithValue("@medico", c.IdMedico);
            cmd.Parameters.AddWithValue("@fecha", c.Fecha ?? DateTime.Now);
            Parametros(cmd, c);
            cmd.ExecuteNonQuery();
            return (int)cmd.LastInsertedId;
        }

        public void Actualizar(int id, ConsultasApi c)
        {
            using var cn = conexion.Conectar();
            using var cmd = new MySqlCommand(@"UPDATE consultas SET Sintomas=@sintomas, Diagnostico=@diagnostico,
                Tratamiento=@tratamiento, Observaciones=@observaciones WHERE IdConsulta=@id", cn);
            Parametros(cmd, c);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public void Eliminar(int id)
        {
            using var cn = conexion.Conectar();
            using var cmd = new MySqlCommand("DELETE FROM consultas WHERE IdConsulta=@id", cn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        private static void Parametros(MySqlCommand cmd, ConsultasApi c)
        {
            cmd.Parameters.AddWithValue("@sintomas", c.Sintomas);
            cmd.Parameters.AddWithValue("@diagnostico", c.Diagnostico);
            cmd.Parameters.AddWithValue("@tratamiento", c.Tratamiento);
            cmd.Parameters.AddWithValue("@observaciones", c.Observaciones);
        }

        private static ConsultasApi Leer(MySqlDataReader dr) => new ConsultasApi
        {
            IdConsulta = dr.GetInt32("IdConsulta"),
            IdCita = dr["IdCita"] as int?,
            IdPaciente = dr.GetInt32("IdPaciente"),
            IdMedico = dr.GetInt32("IdMedico"),
            Fecha = dr.GetDateTime("Fecha"),
            Sintomas = dr["Sintomas"] as string,
            Diagnostico = dr.GetString("Diagnostico"),
            Tratamiento = dr["Tratamiento"] as string,
            Observaciones = dr["Observaciones"] as string
        };
    }
}
