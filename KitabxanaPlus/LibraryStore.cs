using System.Text.Json;

namespace KitabxanaPlus;

public sealed class LibraryStore
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _jsonOptions = new() { WriteIndented = true };

    public LibraryData Data { get; private set; }

    public LibraryStore()
    {
        var folder = Environment.GetEnvironmentVariable("KITABXANA_DATA_DIR");
        if (string.IsNullOrWhiteSpace(folder))
            folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "KitabxanaPlus");
        Directory.CreateDirectory(folder);
        _filePath = Path.Combine(folder, "kitabxana.json");
        Data = Load();
    }

    public int AvailableCopies(Book book) => Math.Max(0, book.Copies - Data.Loans.Count(x => x.BookId == book.Id && x.ReturnedAt == null));
    public Book? FindBook(Guid id) => Data.Books.FirstOrDefault(x => x.Id == id);
    public Reader? FindReader(Guid id) => Data.Readers.FirstOrDefault(x => x.Id == id);

    public void AddBook(Book book)
    {
        EnsureUniqueIsbn(book.Isbn, null);
        Data.Books.Add(book);
        Save();
    }

    public void UpdateBook(Book book)
    {
        EnsureUniqueIsbn(book.Isbn, book.Id);
        var current = FindBook(book.Id) ?? throw new InvalidOperationException("Kitab tapılmadı.");
        var activeLoans = Data.Loans.Count(x => x.BookId == book.Id && x.ReturnedAt == null);
        if (book.Copies < activeLoans) throw new InvalidOperationException("Ümumi nüsxə sayı verilmiş kitab sayından az ola bilməz.");
        current.Title = book.Title;
        current.Author = book.Author;
        current.Category = book.Category;
        current.Isbn = book.Isbn;
        current.Year = book.Year;
        current.Copies = book.Copies;
        Save();
    }

    public void DeleteBook(Guid id)
    {
        if (Data.Loans.Any(x => x.BookId == id)) throw new InvalidOperationException("Borc tarixçəsi olan kitab silinə bilməz.");
        var book = FindBook(id) ?? throw new InvalidOperationException("Kitab tapılmadı.");
        Data.Books.Remove(book);
        Save();
    }

    public void AddReader(Reader reader)
    {
        Data.Readers.Add(reader);
        Save();
    }

    public void UpdateReader(Reader reader)
    {
        var current = FindReader(reader.Id) ?? throw new InvalidOperationException("Oxucu tapılmadı.");
        current.FullName = reader.FullName;
        current.Phone = reader.Phone;
        current.Email = reader.Email;
        Save();
    }

    public void DeleteReader(Guid id)
    {
        if (Data.Loans.Any(x => x.ReaderId == id)) throw new InvalidOperationException("Borc tarixçəsi olan oxucu silinə bilməz.");
        var reader = FindReader(id) ?? throw new InvalidOperationException("Oxucu tapılmadı.");
        Data.Readers.Remove(reader);
        Save();
    }

    public void Borrow(Guid bookId, Guid readerId, DateTime dueAt)
    {
        var book = FindBook(bookId) ?? throw new InvalidOperationException("Kitab tapılmadı.");
        _ = FindReader(readerId) ?? throw new InvalidOperationException("Oxucu tapılmadı.");
        if (AvailableCopies(book) < 1) throw new InvalidOperationException("Bu kitabın boş nüsxəsi yoxdur.");
        if (dueAt.Date < DateTime.Today) throw new InvalidOperationException("Qaytarılma tarixi keçmiş tarix ola bilməz.");
        Data.Loans.Add(new Loan { BookId = bookId, ReaderId = readerId, BorrowedAt = DateTime.Today, DueAt = dueAt.Date });
        Save();
    }

    public void Return(Guid loanId)
    {
        var loan = Data.Loans.FirstOrDefault(x => x.Id == loanId) ?? throw new InvalidOperationException("Borc qeydi tapılmadı.");
        if (loan.ReturnedAt != null) throw new InvalidOperationException("Bu kitab artıq qaytarılıb.");
        loan.ReturnedAt = DateTime.Today;
        Save();
    }

    private LibraryData Load()
    {
        if (File.Exists(_filePath))
        {
            try
            {
                var loaded = JsonSerializer.Deserialize<LibraryData>(File.ReadAllText(_filePath));
                if (loaded != null) return loaded;
            }
            catch (JsonException)
            {
                var backup = _filePath + ".broken-" + DateTime.Now.ToString("yyyyMMdd-HHmmss");
                File.Copy(_filePath, backup, false);
                MessageBox.Show("Məlumat faylı oxunmadı. Zədələnmiş faylın nüsxəsi qorundu:\n" + backup,
                    "Məlumat faylı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        var data = CreateSampleData();
        Data = data;
        Save();
        return data;
    }

    private void Save()
    {
        var temporaryPath = _filePath + ".tmp";
        File.WriteAllText(temporaryPath, JsonSerializer.Serialize(Data, _jsonOptions));
        File.Move(temporaryPath, _filePath, true);
    }

    private void EnsureUniqueIsbn(string isbn, Guid? exceptId)
    {
        if (!string.IsNullOrWhiteSpace(isbn) && Data.Books.Any(x => x.Id != exceptId && string.Equals(x.Isbn, isbn.Trim(), StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("Bu ISBN ilə kitab artıq mövcuddur.");
    }

    private static LibraryData CreateSampleData()
    {
        var data = new LibraryData();
        var book1 = new Book { Title = "Əli və Nino", Author = "Qurban Səid", Category = "Roman", Isbn = "9789952520123", Year = 1937, Copies = 4 };
        var book2 = new Book { Title = "Xəmsə", Author = "Nizami Gəncəvi", Category = "Klassika", Isbn = "9789952442013", Year = 1197, Copies = 3 };
        var book3 = new Book { Title = "1984", Author = "George Orwell", Category = "Distopiya", Isbn = "9780451524935", Year = 1949, Copies = 2 };
        var book4 = new Book { Title = "Balaca şahzadə", Author = "Antoine de Saint-Exupéry", Category = "Povest", Isbn = "9780156012195", Year = 1943, Copies = 5 };
        var reader1 = new Reader { FullName = "Aysel Məmmədova", Phone = "+994 50 123 45 67", Email = "aysel@example.az" };
        var reader2 = new Reader { FullName = "Murad Əliyev", Phone = "+994 55 234 56 78", Email = "murad@example.az" };
        var reader3 = new Reader { FullName = "Leyla Həsənova", Phone = "+994 70 345 67 89", Email = "leyla@example.az" };
        data.Books.AddRange(new[] { book1, book2, book3, book4 });
        data.Readers.AddRange(new[] { reader1, reader2, reader3 });
        data.Loans.Add(new Loan { BookId = book1.Id, ReaderId = reader1.Id, BorrowedAt = DateTime.Today.AddDays(-3), DueAt = DateTime.Today.AddDays(11) });
        data.Loans.Add(new Loan { BookId = book3.Id, ReaderId = reader2.Id, BorrowedAt = DateTime.Today.AddDays(-18), DueAt = DateTime.Today.AddDays(-4) });
        data.Loans.Add(new Loan { BookId = book2.Id, ReaderId = reader3.Id, BorrowedAt = DateTime.Today.AddDays(-25), DueAt = DateTime.Today.AddDays(-11), ReturnedAt = DateTime.Today.AddDays(-12) });
        return data;
    }
}
