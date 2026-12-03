using MySqlConnector;
using CajaInseguraAsocial.Clinica.Usuarios;

namespace CajaInseguraAsocial.ConexionBd
{

    public class UsuariosDatos
    {
        private readonly ConexionBd conexion;

        public UsuariosDatos(ConexionBd conexion)
        {
            this.conexion = conexion;
        }

        public List<UsuariosApi> Listar()
        {
            var lista = new List<UsuariosApi>();
            using var cn = conexion.Conectar();
            using var cmd = new MySqlCommand("SELECT * FROM vw_Usuarios ORDER BY NombreUsuario", cn);
            using var dr = cmd.ExecuteReader();
            while (dr.Read()) lista.Add(Leer(dr));
            return lista;
        }

        public UsuariosApi? Obtener(int id)
        {
            using var cn = conexion.Conectar();
            using var cmd = new MySqlCommand("SELECT * FROM vw_Usuarios WHERE IdUsuario=@id", cn);
            cmd.Parameters.AddWithValue("@id", id);
            using var dr = cmd.ExecuteReader();
            return dr.Read() ? Leer(dr) : null;
        }

        public int Guardar(UsuarioGuardarApi u)
        {
            using var cn = conexion.Conectar();
            using var cmd = new MySqlCommand(@"INSERT INTO usuarios
                (NombreUsuario, ContrasenaHash, IdRol, IdMedico, IdEmpleado, IdPaciente, Activo)
                VALUES (@usuario, UNHEX(SHA2(@contrasena, 256)), @rol, @medico, @empleado, @paciente, @activo)", cn);
            cmd.Parameters.AddWithValue("@usuario", u.NombreUsuario);
            cmd.Parameters.AddWithValue("@contrasena", u.Contrasena);
            Parametros(cmd, u);
            cmd.ExecuteNonQuery();
            return (int)cmd.LastInsertedId;
        }

        // No cambia la contraseña
        public void Actualizar(int id, UsuarioGuardarApi u)
        {
            using var cn = conexion.Conectar();
            using var cmd = new MySqlCommand(@"UPDATE usuarios SET NombreUsuario=@usuario, IdRol=@rol,
                IdMedico=@medico, IdEmpleado=@empleado, IdPaciente=@paciente, Activo=@activo
                WHERE IdUsuario=@id", cn);
            cmd.Parameters.AddWithValue("@usuario", u.NombreUsuario);
            Parametros(cmd, u);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public void CambiarContrasena(int id, string contrasena)
        {
            using var cn = conexion.Conectar();
            using var cmd = new MySqlCommand("CALL sp_CambiarContrasena(@id, @contrasena)", cn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@contrasena", contrasena);
            cmd.ExecuteNonQuery();
        }

        public void Desactivar(int id)
        {
            using var cn = conexion.Conectar();
            using var cmd = new MySqlCommand("UPDATE usuarios SET Activo=0 WHERE IdUsuario=@id", cn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        private static void Parametros(MySqlCommand cmd, UsuarioGuardarApi u)
        {
            cmd.Parameters.AddWithValue("@rol", u.IdRol);
            cmd.Parameters.AddWithValue("@medico", u.IdMedico);
            cmd.Parameters.AddWithValue("@empleado", u.IdEmpleado);
            cmd.Parameters.AddWithValue("@paciente", u.IdPaciente);
            cmd.Parameters.AddWithValue("@activo", u.Activo ? 1 : 0);
        }

        private static UsuariosApi Leer(MySqlDataReader dr) => new UsuariosApi
        {
            IdUsuario = dr.GetInt32("IdUsuario"),
            NombreUsuario = dr.GetString("NombreUsuario"),
            IdRol = dr.GetInt32("IdRol"),
            Rol = dr["Rol"] as string,
            PersonaVinculada = dr["PersonaVinculada"] as string,
            IdMedico = dr["IdMedico"] as int?,
            IdEmpleado = dr["IdEmpleado"] as int?,
            IdPaciente = dr["IdPaciente"] as int?,
            Estado = dr["Estado"] as string,
            FechaCreacion = dr["FechaCreacion"] as DateTime?,
            UltimoAcceso = dr["UltimoAcceso"] as DateTime?
        };
    }
}
