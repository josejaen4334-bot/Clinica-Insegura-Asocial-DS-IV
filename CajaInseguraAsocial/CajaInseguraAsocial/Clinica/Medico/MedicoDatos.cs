using MySqlConnector;
using CajaInseguraAsocial.ConexionBd;
using CajaInseguraAsocial.Clinica.Medico;

namespace Clinica.Medico
{
    public class MedicoDatos
    {
        private readonly ConexionBd conexion;

        public MedicoDatos(ConexionBd conexion)
        {
            this.conexion = conexion;
        }

        public List<MedicosApi> Listar()
        {
            var lista = new List<MedicosApi>();
            using var cn = conexion.Conectar();
            using var cmd = new MySqlCommand("SELECT * FROM medicos ORDER BY Apellido, Nombre", cn);
            using var dr = cmd.ExecuteReader();
            while (dr.Read()) lista.Add(Leer(dr));
            return lista;
        }

        public MedicosApi? Obtener(int id)
        {
            using var cn = conexion.Conectar();
            using var cmd = new MySqlCommand("SELECT * FROM medicos WHERE IdMedico = @id", cn);
            cmd.Parameters.AddWithValue("@id", id);
            using var dr = cmd.ExecuteReader();
            return dr.Read() ? Leer(dr) : null;
        }

        public int Guardar(MedicosApi m)
        {
            using var cn = conexion.Conectar();
            using var cmd = new MySqlCommand(@"INSERT INTO medicos
                (Cedula, Nombre, Apellido, Genero, FechaContratacion,
                 Telefono, Correo, Licencia, IdEspecialidad, Estado)
                VALUES (@cedula, @nombre, @apellido, @genero, @fecha,
                 @telefono, @correo, @licencia, @especialidad, @estado)", cn);
            Parametros(cmd, m);
            cmd.ExecuteNonQuery();
            return (int)cmd.LastInsertedId;
        }

        public void Actualizar(int id, MedicosApi m)
        {
            using var cn = conexion.Conectar();
            using var cmd = new MySqlCommand(@"UPDATE medicos SET Cedula=@cedula, Nombre=@nombre,
                Apellido=@apellido, Genero=@genero, FechaContratacion=@fecha, Telefono=@telefono,
                Correo=@correo, Licencia=@licencia, IdEspecialidad=@especialidad, Estado=@estado
                WHERE IdMedico=@id", cn);
            Parametros(cmd, m);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public void Desactivar(int id)
        {
            using var cn = conexion.Conectar();
            using var cmd = new MySqlCommand("UPDATE medicos SET Estado='Inactivo' WHERE IdMedico=@id", cn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        private static void Parametros(MySqlCommand cmd, MedicosApi m)
        {
            cmd.Parameters.AddWithValue("@cedula", m.Cedula);
            cmd.Parameters.AddWithValue("@nombre", m.Nombre);
            cmd.Parameters.AddWithValue("@apellido", m.Apellido);
            cmd.Parameters.AddWithValue("@genero", m.Genero);
            cmd.Parameters.AddWithValue("@fecha", m.FechaContratacion.Date);
            cmd.Parameters.AddWithValue("@telefono", m.Telefono);
            cmd.Parameters.AddWithValue("@correo", m.Correo);
            cmd.Parameters.AddWithValue("@licencia", m.Licencia);
            cmd.Parameters.AddWithValue("@especialidad", m.IdEspecialidad);
            cmd.Parameters.AddWithValue("@estado", m.Estado);
        }

        private static MedicosApi Leer(MySqlDataReader dr) => new MedicosApi
        {
            IdMedico = dr.GetInt32("IdMedico"),
            Cedula = dr.GetString("Cedula"),
            Nombre = dr.GetString("Nombre"),
            Apellido = dr.GetString("Apellido"),
            Genero = dr.GetString("Genero"),
            FechaContratacion = dr.GetDateTime("FechaContratacion"),
            Telefono = dr["Telefono"] as string,
            Correo = dr["Correo"] as string,
            Licencia = dr.GetString("Licencia"),
            IdEspecialidad = dr.GetInt32("IdEspecialidad"),
            Estado = dr.GetString("Estado")
        };
    }
}