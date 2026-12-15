using System.Data;
using System.Globalization;

namespace KitabxanaPlus.Forms;

public partial class DashboardForm : Form
{
    private LibraryStore? _store;

    public DashboardForm()
    {
        InitializeComponent();
        UiTheme.StyleGrid(dgvRecent);
        UiTheme.StyleButton(btnNavHome);
        UiTheme.StyleButton(btnNavBooks);
        UiTheme.StyleButton(btnNavReaders);
        UiTheme.StyleButton(btnNavLoans);
        UiTheme.StyleButton(btnNavReports);
        UiTheme.StyleButton(btnQuickBooks);
        UiTheme.StyleButton(btnQuickReaders);
        UiTheme.StyleButton(btnQuickLoans);
        lblDate.Text = DateTime.Today.ToString("dddd, dd MMMM yyyy", CultureInfo.GetCultureInfo("az-Latn-AZ"));
    }

    public DashboardForm(LibraryStore store) : this()
    {
        _store = store;
        RefreshDashboard();
    }

    private void btnNavHome_Click(object? sender, EventArgs e) => RefreshDashboard();
    private void btnNavBooks_Click(object? sender, EventArgs e) => OpenPage(new BooksForm(_store!));
    private void btnNavReaders_Click(object? sender, EventArgs e) => OpenPage(new MembersForm(_store!));
    private void btnNavLoans_Click(object? sender, EventArgs e) => OpenPage(new LoansForm(_store!));
    private void btnNavReports_Click(object? sender, EventArgs e) => OpenPage(new ReportsForm(_store!));
    private void btnQuickBooks_Click(object? sender, EventArgs e) => OpenPage(new BooksForm(_store!));
    private void btnQuickReaders_Click(object? sender, EventArgs e) => OpenPage(new MembersForm(_store!));
    private void btnQuickLoans_Click(object? sender, EventArgs e) => OpenPage(new LoansForm(_store!));

    private void OpenPage(Form page)
    {
        using (page) page.ShowDialog(this);
        RefreshDashboard();
    }

    private void RefreshDashboard()
    {
        if (_store == null) return;
        lblBookCopies.Text = _store.Data.Books.Sum(x => x.Copies).ToString("N0");
        lblReaderCount.Text = _store.Data.Readers.Count.ToString("N0");
        lblActiveLoans.Text = _store.Data.Loans.Count(x => x.ReturnedAt == null).ToString("N0");
        lblOverdue.Text = _store.Data.Loans.Count(x => x.ReturnedAt == null && x.DueAt.Date < DateTime.Today).ToString("N0");

        var table = new DataTable();
        table.Columns.Add("Kitab", typeof(string));
        table.Columns.Add("Oxucu", typeof(string));
        table.Columns.Add("Son tarix", typeof(string));
        table.Columns.Add("Vəziyyət", typeof(string));
        foreach (var loan in _store.Data.Loans.OrderByDescending(x => x.BorrowedAt).Take(8))
        {
            var book = _store.FindBook(loan.BookId);
            var reader = _store.FindReader(loan.ReaderId);
            var status = loan.ReturnedAt.HasValue ? "Qaytarılıb" : loan.DueAt.Date < DateTime.Today ? "Gecikib" : "Borcdadır";
            table.Rows.Add(book?.Title ?? "Silinmiş kitab", reader?.FullName ?? "Silinmiş oxucu", loan.DueAt.ToString("dd.MM.yyyy"), status);
        }
        dgvRecent.DataSource = table;
        statusLabel.Text = "Məlumatlar avtomatik saxlanılır · " + DateTime.Now.ToString("HH:mm");
    }

    private void lblBrand_Click(object sender, EventArgs e)
    {

    }

    private void lblBrandSub_Click(object sender, EventArgs e)
    {

    }
}
