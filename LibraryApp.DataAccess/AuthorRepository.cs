using LibraryApp.Entities;
using Microsoft.Data.SqlClient;

namespace LibraryApp.DataAccess;

public sealed class AuthorRepository(IDbConnectionFactory factory) : SqlRepository<Author>(factory), IBaseRepository<Author>
{
    protected override string TableName => "Authors";
    protected override string SelectColumns => "Id, FullName, Country";
    protected override IReadOnlyList<(string Name, object? Value)> GetValues(Author item) =>
        [("FullName", item.FullName), ("Country", item.Country)];
    protected override Author ReadEntity(SqlDataReader reader) => new()
    {
        Id = reader.GetInt32(0), FullName = reader.GetString(1), Country = reader.IsDBNull(2) ? null : reader.GetString(2)
    };
    protected override int GetId(Author item) => item.Id;
    protected override void SetId(Author item, int id) => item.Id = id;
}
