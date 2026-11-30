using MySqlConnector;
namespace CajaInseguraAsocial.ConexionBd;

public class PacienteDatos(ConexionBd conexion)
{
    private readonly ConexionBd conexion = conexion;

    public List<PacienteApi> Listar()
    {
        var lista = new List<PacienteApi>();
        using var cn = conexion.Conectar();
        using var cmd = new MySqlCommand("SELECT * FROM pacientes WHERE Activo=1 ORDER BY Apellido, Nombre", cn);
        using var dr = cmd.ExecuteReader();
        while (dr.Read()) lista.Add(Leer(dr));
        return lista;
    }

    public PacienteApi? Obtener(int id)
    {
        using var cn = conexion.Conectar();
        using var cmd = new MySqlCommand("SELECT * FROM pacientes WHERE IdPaciente=@id AND Activo = 1", cn);
        cmd.Parameters.AddWithValue("@id", id);
        using var dr = cmd.ExecuteReader();
        return dr.Read() ? Leer(dr) : null;
    }

    public int Guardar(PacienteApi p)
    {
        using var cn = conexion.Conectar();
        using var cmd = new MySqlCommand(@"INSERT INTO pacientes
                (Cedula, Nombre, Apellido, Genero, FechaNacimiento, Telefono, Correo, Direccion, TipoSangre)
                VALUES (@cedula, @nombre, @apellido, @genero, @fecha, @telefono, @correo, @direccion, @sangre)", cn);
        Parametros(cmd, p);
        cmd.ExecuteNonQuery();
        return (int)cmd.LastInsertedId;
    }

    public void Actualizar(int id, PacienteApi p)
    {
        using var cn = conexion.Conectar();
        using var cmd = new MySqlCommand(@"UPDATE pacientes SET Cedula=@cedula, Nombre=@nombre, Apellido=@apellido, 
            Genero=@genero, FechaNacimiento=@fecha, Telefono=@telefono, Correo=@correo, Direccion=@direccion,
            TipoSangre=@sangre WHERE IdPaciente=@id", cn);
        Parametros(cmd, p);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    public void Desactivar(int id)
    {
        using var cn = conexion.Conectar();
        using var cmd = new MySqlCommand("UPDATE pacientes SET activo=0 WHERE IdPaciente=@id", cn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    private static void Parametros(MySqlCommand cmd, PacienteApi p)
    {
        cmd.Parameters.AddWithValue("@cedula", p.Cedula);
        cmd.Parameters.AddWithValue("@nombre", p.Nombre);
        cmd.Parameters.AddWithValue("@apellido", p.Apellido);
        cmd.Parameters.AddWithValue("@genero", p.Genero);
        cmd.Parameters.AddWithValue("@fecha", p.FechaNacimiento.Date);
        cmd.Parameters.AddWithValue("@telefono", p.Telefono);
        cmd.Parameters.AddWithValue("@correo", p.Correo);
        cmd.Parameters.AddWithValue("@direccion", p.Direccion);
        cmd.Parameters.AddWithValue("@sangre", string.IsNullOrWhiteSpace(p.TipoSangre) ? null : p.TipoSangre);
    }

    private static PacienteApi Leer(MySqlDataReader dr) => new PacienteApi
    {
        IdPaciente = dr.GetInt32("IdPaciente"),
        Cedula = dr.GetString("Cedula"),
        Nombre = dr.GetString("Nombre"),
        Apellido = dr.GetString("Apellido"),
        Genero = dr.GetString("Genero"),
        FechaNacimiento = dr.GetDateTime("FechaNacimiento"),
        Telefono = dr["Telefono"] as string,
        Correo = dr["Correo"] as string,
        Direccion = dr["Direccion"] as string,
        TipoSangre = dr["TipoSangre"] as string
    };
}