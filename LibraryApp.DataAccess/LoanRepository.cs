using LibraryApp.Entities;
using Microsoft.Data.SqlClient;

namespace LibraryApp.DataAccess;

public sealed class LoanRepository(IDbConnectionFactory factory) : SqlRepository<Loan>(factory), IBaseRepository<Loan>
{
    protected override string TableName => "Loans";
    protected override string SelectColumns => "Id, BookId, MemberId, LoanDate, DueDate, ReturnedAt";
    protected override IReadOnlyList<(string Name, object? Value)> GetValues(Loan item) =>
        [("BookId", item.BookId), ("MemberId", item.MemberId), ("LoanDate", item.LoanDate), ("DueDate", item.DueDate), ("ReturnedAt", item.ReturnedAt)];
    protected override Loan ReadEntity(SqlDataReader reader) => new()
    {
        Id = reader.GetInt32(0), BookId = reader.GetInt32(1), MemberId = reader.GetInt32(2),
        LoanDate = reader.GetDateTime(3), DueDate = reader.GetDateTime(4), ReturnedAt = reader.IsDBNull(5) ? null : reader.GetDateTime(5)
    };
    protected override int GetId(Loan item) => item.Id;
    protected override void SetId(Loan item, int id) => item.Id = id;
}
