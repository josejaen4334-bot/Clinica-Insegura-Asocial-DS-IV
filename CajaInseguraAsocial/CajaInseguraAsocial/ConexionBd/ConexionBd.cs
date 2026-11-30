using MySqlConnector;

namespace CajaInseguraAsocial.ConexionBd
{
    public class ConexionBd
    {
        private readonly string _connectionString;

        public ConexionBd(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ClinicaCIA")
                ?? throw new InvalidOperationException("No se encontro 'ClinicaCIA'");
        }

        public string GetConnectionString() => _connectionString;

        public MySqlConnection Conectar()
        {
            var cn = new MySqlConnection(_connectionString);
            cn.Open();
            return cn;
        }
    }
}