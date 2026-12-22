using LibraryApp.DataAccess;
using LibraryApp.Entities;

namespace LibraryApp.Business;

public sealed class LibraryServices(IDbConnectionFactory connectionFactory)
{
    public IBaseRepository<Author> Authors { get; } = new AuthorRepository(connectionFactory);
    public IBaseRepository<Book> Books { get; } = new BookRepository(connectionFactory);
    public IBaseRepository<Member> Members { get; } = new MemberRepository(connectionFactory);
    public IBaseRepository<Loan> Loans { get; } = new LoanRepository(connectionFactory);
}
