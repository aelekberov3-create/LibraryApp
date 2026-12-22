namespace LibraryApp.Entities;

public sealed class Author
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? Country { get; set; }
}
