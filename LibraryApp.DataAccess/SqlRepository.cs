using LibraryApp.Entities;
using Microsoft.Data.SqlClient;

namespace LibraryApp.DataAccess;

public abstract class SqlRepository<T>(IDbConnectionFactory connectionFactory) : IBaseRepository<T>
    where T : class
{
    protected abstract string TableName { get; }
    protected abstract string SelectColumns { get; }
    protected abstract IReadOnlyList<(string Name, object? Value)> GetValues(T entity);
    protected abstract T ReadEntity(SqlDataReader reader);
    protected abstract int GetId(T entity);
    protected abstract void SetId(T entity, int id);

    public IReadOnlyList<T> GetAll()
    {
        using var connection = connectionFactory.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = $"SELECT {SelectColumns} FROM dbo.{TableName} ORDER BY Id;";
        connection.Open();
        using var reader = command.ExecuteReader();
        var rows = new List<T>();
        while (reader.Read()) rows.Add(ReadEntity(reader));
        return rows;
    }

    public T? GetById(int id)
    {
        using var connection = connectionFactory.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = $"SELECT {SelectColumns} FROM dbo.{TableName} WHERE Id = @Id;";
        command.Parameters.AddWithValue("@Id", id);
        connection.Open();
        using var reader = command.ExecuteReader();
        return reader.Read() ? ReadEntity(reader) : null;
    }

    public int Add(T entity)
    {
        var values = GetValues(entity);
        var columns = string.Join(", ", values.Select(value => $"[{value.Name}]"));
        var parameters = string.Join(", ", values.Select((_, index) => $"@p{index}"));
        using var connection = connectionFactory.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = $"INSERT INTO dbo.{TableName} ({columns}) OUTPUT INSERTED.Id VALUES ({parameters});";
        AddParameters(command, values);
        connection.Open();
        var id = Convert.ToInt32(command.ExecuteScalar());
        SetId(entity, id);
        return id;
    }

    public bool Update(T entity)
    {
        var values = GetValues(entity);
        var assignments = string.Join(", ", values.Select((value, index) => $"[{value.Name}] = @p{index}"));
        using var connection = connectionFactory.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = $"UPDATE dbo.{TableName} SET {assignments} WHERE Id = @Id;";
        AddParameters(command, values);
        command.Parameters.AddWithValue("@Id", GetId(entity));
        connection.Open();
        return command.ExecuteNonQuery() > 0;
    }

    public bool Delete(int id)
    {
        using var connection = connectionFactory.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = $"DELETE FROM dbo.{TableName} WHERE Id = @Id;";
        command.Parameters.AddWithValue("@Id", id);
        connection.Open();
        return command.ExecuteNonQuery() > 0;
    }

    private static void AddParameters(SqlCommand command, IReadOnlyList<(string Name, object? Value)> values)
    {
        for (var index = 0; index < values.Count; index++)
            command.Parameters.AddWithValue($"@p{index}", values[index].Value ?? DBNull.Value);
    }
}
