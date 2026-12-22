using System.Configuration;
using LibraryApp.Business;
using LibraryApp.DataAccess;
using LibraryApp.Entities;
using Microsoft.Data.SqlClient;

var connectionString = ConfigurationManager.ConnectionStrings["LibraryDb"]?.ConnectionString
    ?? throw new InvalidOperationException("LibraryDb connection string was not found in App.config.");
var services = new LibraryServices(new SqlConnectionFactory(connectionString));

Console.WriteLine("LibraryApp — kitabxana idarəetmə nümunəsi");
Console.WriteLine("1. Bütün kitabları göstər");
Console.WriteLine("2. Müəllif əlavə et");
Console.WriteLine("3. Kitab əlavə et");
Console.WriteLine("4. Üzv əlavə et");
Console.WriteLine("5. Kitabın verilməsini qeydə al");
Console.Write("Seçim: ");

try
{
    switch (Console.ReadLine())
    {
        case "1":
            foreach (var existingBook in services.Books.GetAll())
                Console.WriteLine($"#{existingBook.Id}: {existingBook.Title} | ISBN: {existingBook.Isbn} | Müəllif ID: {existingBook.AuthorId}");
            break;
        case "2":
            var author = new Author { FullName = Ask("Müəllifin adı: "), Country = AskOptional("Ölkə (boş qala bilər): ") };
            Console.WriteLine($"Müəllif əlavə olundu. ID: {services.Authors.Add(author)}");
            break;
        case "3":
            var authors = services.Authors.GetAll();
            if (authors.Count == 0)
            {
                Console.WriteLine("Əvvəlcə 2-ci seçimlə müəllif əlavə edin.");
                break;
            }

            Console.WriteLine("Mövcud müəlliflər:");
            foreach (var existingAuthor in authors)
                Console.WriteLine($"#{existingAuthor.Id}: {existingAuthor.FullName}");

            var authorId = ParseInt(Ask("Müəllif ID-si: "));
            if (services.Authors.GetById(authorId) is null)
            {
                Console.WriteLine($"Müəllif ID-si {authorId} tapılmadı. Siyahıdakı ID-lərdən birini seçin.");
                break;
            }

            var book = new Book
            {
                Title = Ask("Kitabın adı: "), Isbn = Ask("ISBN: "),
                PublishedYear = ParseOptionalInt(AskOptional("Nəşr ili (boş qala bilər): ")),
                AuthorId = authorId
            };
            Console.WriteLine($"Kitab əlavə olundu. ID: {services.Books.Add(book)}");
            break;
        case "4":
            var member = new Member { FullName = Ask("Üzvün adı: "), Email = Ask("E-poçt: ") };
            Console.WriteLine($"Üzv əlavə olundu. ID: {services.Members.Add(member)}");
            break;
        case "5":
            var loan = new Loan
            {
                BookId = ParseInt(Ask("Kitab ID-si: ")), MemberId = ParseInt(Ask("Üzv ID-si: ")),
                LoanDate = DateTime.Today, DueDate = DateTime.Today.AddDays(14)
            };
            Console.WriteLine($"Verilmə qeydə alındı. ID: {services.Loans.Add(loan)}; qaytarılma tarixi: {loan.DueDate:d}");
            break;
        default:
            Console.WriteLine("Menyu seçimi tapılmadı.");
            break;
    }
}
catch (SqlException ex)
{
    Console.Error.WriteLine($"SQL xətası: {ex.Message}");
    Console.Error.WriteLine("LibraryDB bazasının SQL/LibraryDB.sql skripti ilə yaradıldığını və App.config bağlantı sətrini yoxlayın.");
}
catch (FormatException)
{
    Console.Error.WriteLine("ID və ya il üçün düzgün tam ədəd daxil edin.");
}

static string Ask(string label)
{
    Console.Write(label);
    return Console.ReadLine()?.Trim() ?? string.Empty;
}

static string? AskOptional(string label)
{
    var value = Ask(label);
    return string.IsNullOrWhiteSpace(value) ? null : value;
}

static int ParseInt(string value) => int.Parse(value);
static int? ParseOptionalInt(string? value) => string.IsNullOrWhiteSpace(value) ? null : int.Parse(value);
