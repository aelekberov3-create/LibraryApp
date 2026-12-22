namespace LibraryApp.Entities;

public sealed class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Isbn { get; set; } = string.Empty;
    public int? PublishedYear { get; set; }
    public int AuthorId { get; set; }
}
