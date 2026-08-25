using Npgsql;

namespace Ferreteria.Data
{
    public class ConexionDB
    {
        private readonly string connectionString = "Host=localhost;Port=5432;Database=ferreteria_cristina;Username=postgres;Password=postgres123";
        public NpgsqlConnection ObtenerConexion()
        {
            return new NpgsqlConnection(connectionString);
        }
    }
}