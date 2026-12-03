using CajaInseguraAsocial.Clinica.Empleados;
using CajaInseguraAsocial.Clinica.Medico;
using MySqlConnector;

namespace CajaInseguraAsocial.ConexionBd
{
    public class EmpleadoDatos
    {
        private readonly ConexionBd conexion;

        public EmpleadoDatos(ConexionBd conexion)
        {
            this.conexion = conexion;
        }

        public List<EmpleadoApi> Listar()
        {
            var lista = new List<EmpleadoApi>();
            using var cn = conexion.Conectar();
            using var cmd = new MySqlCommand("SELECT * FROM empleados ORDER BY Apellido, Nombre", cn);
            using var dr = cmd.ExecuteReader();
            while (dr.Read()) lista.Add(Leer(dr));
            return lista;
        }


        public EmpleadoApi? Obtener(int id)
        {
            using var cn = conexion.Conectar();
            using var cmd = new MySqlCommand("SELECT * FROM empleados WHERE IdEmpleado=@id");
            cmd.Parameters.AddWithValue("@id", id);
            using var dr = cmd.ExecuteReader();
            return dr.Read() ? Leer(dr) : null;
        }

        public int Guardar(EmpleadoApi e)
        {
            using var cn = conexion.Conectar();
            using var cmd = new MySqlCommand(@"INSERT INTO empleados (Cedula, Nombre, Apellido, Genero, FechaContratacion,
                Telefono, Correo, IdCargo, Estado) VALUES (@cedula, @nombre, @apellido, @genero, @fecha, @telefono, @correo,
                @cargo, @estado)", cn);
            Parametros(cmd, e);
            cmd.ExecuteNonQuery();
            return(int)cmd.LastInsertedId;
        }

        public void Actualizar(int id, EmpleadoApi e)
        {
            using var cn = conexion.Conectar();
            using var cmd = new MySqlCommand(@"UPDATE empleados SET Cedula=@cedula, Nombre=@nombre, @Apellido=@apellido,
            Genero=@genero, FechaContratacion=@fecha, Telefono=@telefono, Correo=@correo, Cargo=@cargo, Estado=@estado", cn);
            Parametros(cmd, e);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public void Desactivar(int id)
        {
            using var cn = conexion.Conectar();
            using var cmd = new MySqlCommand("UPDATE empleados SET Estado='Inactivo' WHERE IdEmpleado=@id",cn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        private static void Parametros(MySqlCommand cmd, EmpleadoApi e)
        {
            cmd.Parameters.AddWithValue("@cedula", e.Cedula);
            cmd.Parameters.AddWithValue("@nombre", e.Nombre);
            cmd.Parameters.AddWithValue("@apellido", e.Apellido);
            cmd.Parameters.AddWithValue("@genero", e.Genero);
            cmd.Parameters.AddWithValue("@fecha", e.FechaContratacion.Date);
            cmd.Parameters.AddWithValue("@telefono", e.Telefono);
            cmd.Parameters.AddWithValue("@correo", e.Correo);
            cmd.Parameters.AddWithValue("@cargo", e.IdCargo);
            cmd.Parameters.AddWithValue("@estado", e.Estado);
        }

        private static EmpleadoApi Leer(MySqlDataReader dr) => new EmpleadoApi
        {
            IdEmpleado = dr.GetInt32("IdEmpleado"),
            Cedula = dr.GetString("Cedula"),
            Nombre = dr.GetString("Nombre"),
            Apellido = dr.GetString("Apellido"),
            Genero = dr.GetString("Genero"),
            FechaContratacion = dr.GetDateTime("FechaContratacion"),
            Telefono = dr["Telefono"] as string,
            Correo = dr["Correo"] as string,
            IdCargo = dr.GetInt32("IdCargo"),
            Estado = dr.GetString("Estado")
        };
    }
}