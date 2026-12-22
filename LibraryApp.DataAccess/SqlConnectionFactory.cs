using Microsoft.Data.SqlClient;

namespace LibraryApp.DataAccess;

public interface IDbConnectionFactory
{
    SqlConnection CreateConnection();
}

public sealed class SqlConnectionFactory(string connectionString) : IDbConnectionFactory
{
    public SqlConnection CreateConnection() => new(connectionString);
}
