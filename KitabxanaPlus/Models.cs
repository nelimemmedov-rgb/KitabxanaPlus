namespace KitabxanaPlus;

public sealed class Book
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public string Category { get; set; } = "";
    public string Isbn { get; set; } = "";
    public int Year { get; set; }
    public int Copies { get; set; }
}

public sealed class Reader
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string FullName { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Email { get; set; } = "";
    public DateTime RegisteredAt { get; set; } = DateTime.Today;
}

public sealed class Loan
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid BookId { get; set; }
    public Guid ReaderId { get; set; }
    public DateTime BorrowedAt { get; set; } = DateTime.Today;
    public DateTime DueAt { get; set; } = DateTime.Today.AddDays(14);
    public DateTime? ReturnedAt { get; set; }
}

public sealed class LibraryData
{
    public List<Book> Books { get; set; } = new();
    public List<Reader> Readers { get; set; } = new();
    public List<Loan> Loans { get; set; } = new();
}
