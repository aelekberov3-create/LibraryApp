using LibraryApp.Entities;
using Microsoft.Data.SqlClient;

namespace LibraryApp.DataAccess;

public sealed class BookRepository(IDbConnectionFactory factory) : SqlRepository<Book>(factory), IBaseRepository<Book>
{
    protected override string TableName => "Books";
    protected override string SelectColumns => "Id, Title, Isbn, PublishedYear, AuthorId";
    protected override IReadOnlyList<(string Name, object? Value)> GetValues(Book item) =>
        [("Title", item.Title), ("Isbn", item.Isbn), ("PublishedYear", item.PublishedYear), ("AuthorId", item.AuthorId)];
    protected override Book ReadEntity(SqlDataReader reader) => new()
    {
        Id = reader.GetInt32(0), Title = reader.GetString(1), Isbn = reader.GetString(2),
        PublishedYear = reader.IsDBNull(3) ? null : reader.GetInt32(3), AuthorId = reader.GetInt32(4)
    };
    protected override int GetId(Book item) => item.Id;
    protected override void SetId(Book item, int id) => item.Id = id;
}
