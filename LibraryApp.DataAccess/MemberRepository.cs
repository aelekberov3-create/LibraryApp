using LibraryApp.Entities;
using Microsoft.Data.SqlClient;

namespace LibraryApp.DataAccess;

public sealed class MemberRepository(IDbConnectionFactory factory) : SqlRepository<Member>(factory), IBaseRepository<Member>
{
    protected override string TableName => "Members";
    protected override string SelectColumns => "Id, FullName, Email";
    protected override IReadOnlyList<(string Name, object? Value)> GetValues(Member item) =>
        [("FullName", item.FullName), ("Email", item.Email)];
    protected override Member ReadEntity(SqlDataReader reader) => new()
    {
        Id = reader.GetInt32(0), FullName = reader.GetString(1), Email = reader.GetString(2)
    };
    protected override int GetId(Member item) => item.Id;
    protected override void SetId(Member item, int id) => item.Id = id;
}
