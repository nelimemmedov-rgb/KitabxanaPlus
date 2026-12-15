using System.Data;
using System.Text;

namespace KitabxanaPlus.Forms;

public partial class ReportsForm : Form
{
    private LibraryStore? _store;

    public ReportsForm()
    {
        InitializeComponent();
        UiTheme.StyleGrid(dgvPopular);
        UiTheme.StyleGrid(dgvOverdue);
        UiTheme.StyleButton(btnExport, primary: true);
    }

    public ReportsForm(LibraryStore store) : this()
    {
        _store = store;
        RefreshReport();
    }

    private void RefreshReport()
    {
        if (_store == null) return;
        lblBookCount.Text = _store.Data.Books.Sum(x => x.Copies).ToString("N0");
        lblReaderCount.Text = _store.Data.Readers.Count.ToString("N0");
        lblActiveCount.Text = _store.Data.Loans.Count(x => x.ReturnedAt == null).ToString("N0");
        lblLateCount.Text = _store.Data.Loans.Count(x => x.ReturnedAt == null && x.DueAt.Date < DateTime.Today).ToString("N0");

        var popular = new DataTable();
        popular.Columns.Add("Kitab", typeof(string)); popular.Columns.Add("Müəllif", typeof(string)); popular.Columns.Add("Verilmə sayı", typeof(int));
        foreach (var book in _store.Data.Books.OrderByDescending(b => _store.Data.Loans.Count(l => l.BookId == b.Id)).ThenBy(b => b.Title).Take(12))
            popular.Rows.Add(book.Title, book.Author, _store.Data.Loans.Count(l => l.BookId == book.Id));
        dgvPopular.DataSource = popular;

        var overdue = new DataTable();
        overdue.Columns.Add("Kitab", typeof(string)); overdue.Columns.Add("Oxucu", typeof(string)); overdue.Columns.Add("Telefon", typeof(string));
        overdue.Columns.Add("Son tarix", typeof(string)); overdue.Columns.Add("Gecikmə", typeof(string));
        foreach (var loan in _store.Data.Loans.Where(x => x.ReturnedAt == null && x.DueAt.Date < DateTime.Today).OrderBy(x => x.DueAt))
        {
            var book = _store.FindBook(loan.BookId); var reader = _store.FindReader(loan.ReaderId);
            overdue.Rows.Add(book?.Title ?? "Silinmiş kitab", reader?.FullName ?? "Silinmiş oxucu", reader?.Phone ?? "—",
                loan.DueAt.ToString("dd.MM.yyyy"), (DateTime.Today - loan.DueAt.Date).Days + " gün");
        }
        dgvOverdue.DataSource = overdue;
        statusLabel.Text = $"Hesabat yeniləndi · {DateTime.Now:dd.MM.yyyy HH:mm}";
    }

    private void btnExport_Click(object? sender, EventArgs e)
    {
        if (_store == null) return;
        using var dialog = new SaveFileDialog
        {
            Title = "Hesabatı saxla", Filter = "CSV faylı (*.csv)|*.csv",
            FileName = "kitabxana-hesabati-" + DateTime.Today.ToString("yyyy-MM-dd") + ".csv",
            AddExtension = true, DefaultExt = "csv"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            var csv = new StringBuilder();
            csv.AppendLine("Hesabat;Dəyər");
            csv.AppendLine($"Kitab nüsxələri;{_store.Data.Books.Sum(x => x.Copies)}");
            csv.AppendLine($"Oxucular;{_store.Data.Readers.Count}");
            csv.AppendLine($"Aktiv borclar;{_store.Data.Loans.Count(x => x.ReturnedAt == null)}");
            csv.AppendLine($"Gecikmiş borclar;{_store.Data.Loans.Count(x => x.ReturnedAt == null && x.DueAt.Date < DateTime.Today)}");
            csv.AppendLine(); csv.AppendLine("Kitab;Oxucu;Telefon;Verilmə;Son tarix;Qaytarılma;Vəziyyət");
            foreach (var loan in _store.Data.Loans.OrderByDescending(x => x.BorrowedAt))
            {
                var book = _store.FindBook(loan.BookId); var reader = _store.FindReader(loan.ReaderId);
                var state = loan.ReturnedAt.HasValue ? "Qaytarılıb" : loan.DueAt.Date < DateTime.Today ? "Gecikib" : "Borcdadır";
                var values = new[] { book?.Title ?? "", reader?.FullName ?? "", reader?.Phone ?? "", loan.BorrowedAt.ToString("dd.MM.yyyy"), loan.DueAt.ToString("dd.MM.yyyy"), loan.ReturnedAt?.ToString("dd.MM.yyyy") ?? "", state };
                csv.AppendLine(string.Join(';', values.Select(EscapeCsv)));
            }
            File.WriteAllText(dialog.FileName, "\uFEFF" + csv, new UTF8Encoding(true));
            MessageBox.Show(this, "Hesabat saxlanıldı:\n" + dialog.FileName, "CSV ixracı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Hesabat yazılmadı.\n\n" + ex.Message, "CSV ixracı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private static string EscapeCsv(string value) => "\"" + value.Replace("\"", "\"\"") + "\"";
}
