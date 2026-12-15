using System.Data;

namespace KitabxanaPlus.Forms;

public partial class LoansForm : Form
{
    private LibraryStore? _store;
    private Guid? _selectedLoanId;

    public LoansForm()
    {
        InitializeComponent();
        UiTheme.StyleGrid(dgvLoans);
        UiTheme.StyleButton(btnBorrow, primary: true);
        UiTheme.StyleButton(btnReturn);
    }

    public LoansForm(LibraryStore store) : this()
    {
        _store = store;
        RefreshPickers();
        RefreshLoans();
    }

    private void RefreshPickers()
    {
        if (_store == null) return;
        var bookId = cboBook.SelectedValue is Guid oldBook ? oldBook : Guid.Empty;
        var readerId = cboReader.SelectedValue is Guid oldReader ? oldReader : Guid.Empty;
        cboBook.DataSource = _store.Data.Books.OrderBy(x => x.Title)
            .Select(x => new PickerItem(x.Id, $"{x.Title}  ·  {_store.AvailableCopies(x)} boş")).ToList();
        cboBook.DisplayMember = nameof(PickerItem.Label); cboBook.ValueMember = nameof(PickerItem.Id);
        cboReader.DataSource = _store.Data.Readers.OrderBy(x => x.FullName)
            .Select(x => new PickerItem(x.Id, x.FullName)).ToList();
        cboReader.DisplayMember = nameof(PickerItem.Label); cboReader.ValueMember = nameof(PickerItem.Id);
        if (bookId != Guid.Empty) cboBook.SelectedValue = bookId;
        if (readerId != Guid.Empty) cboReader.SelectedValue = readerId;
        btnBorrow.Enabled = _store.Data.Readers.Count > 0 && _store.Data.Books.Any(x => _store.AvailableCopies(x) > 0);
        if (_store.Data.Readers.Count == 0) statusLabel.Text = "Əvvəlcə oxucu qeydiyyata alın.";
        else if (!_store.Data.Books.Any(x => _store.AvailableCopies(x) > 0)) statusLabel.Text = "Hazırda boş kitab nüsxəsi yoxdur.";
    }

    private void btnBorrow_Click(object? sender, EventArgs e)
    {
        if (_store == null) return;
        if (cboBook.SelectedValue is not Guid bookId || cboReader.SelectedValue is not Guid readerId)
        {
            ShowMessage("Kitab və oxucu seçilməlidir.", MessageBoxIcon.Warning); return;
        }
        try
        {
            _store.Borrow(bookId, readerId, dtpDue.Value);
            RefreshPickers(); RefreshLoans();
            ShowMessage("Kitab oxucuya verildi.", MessageBoxIcon.Information);
        }
        catch (Exception ex) { ShowMessage(ex.Message, MessageBoxIcon.Warning); }
    }

    private void btnReturn_Click(object? sender, EventArgs e)
    {
        if (_store == null || _selectedLoanId == null) { ShowMessage("Qaytarmaq üçün jurnaldan borc sətri seçin.", MessageBoxIcon.Warning); return; }
        var loan = _store.Data.Loans.FirstOrDefault(x => x.Id == _selectedLoanId.Value);
        if (loan == null || loan.ReturnedAt != null) { ShowMessage("Seçilmiş sətir aktiv borc deyil.", MessageBoxIcon.Warning); return; }
        if (MessageBox.Show(this, "Kitabın qaytarıldığını təsdiqləyirsiniz?", "Təsdiq", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try
        {
            _store.Return(_selectedLoanId.Value); _selectedLoanId = null;
            RefreshPickers(); RefreshLoans();
            ShowMessage("Kitab qaytarıldı. Boş nüsxə sayı yeniləndi.", MessageBoxIcon.Information);
        }
        catch (Exception ex) { ShowMessage(ex.Message, MessageBoxIcon.Warning); }
    }

    private void txtSearch_TextChanged(object? sender, EventArgs e) => RefreshLoans();
    private void cboFilter_SelectedIndexChanged(object? sender, EventArgs e) => RefreshLoans();

    private void dgvLoans_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dgvLoans.Rows[e.RowIndex].Cells["Id"].Value is not Guid id) return;
        _selectedLoanId = id;
        statusLabel.Text = "Borc sətri seçildi. Qaytarmaq üçün düyməni basın.";
    }

    private void RefreshLoans()
    {
        if (_store == null) return;
        var term = txtSearch.Text.Trim();
        var filter = cboFilter.SelectedItem?.ToString() ?? "Hamısı";
        var loans = _store.Data.Loans.OrderByDescending(x => x.BorrowedAt).Where(loan =>
        {
            var book = _store.FindBook(loan.BookId); var reader = _store.FindReader(loan.ReaderId);
            var state = loan.ReturnedAt.HasValue ? "Qaytarılıb" : loan.DueAt.Date < DateTime.Today ? "Gecikib" : "Borcdadır";
            var search = string.IsNullOrEmpty(term) || (book?.Title.Contains(term, StringComparison.CurrentCultureIgnoreCase) ?? false)
                || (reader?.FullName.Contains(term, StringComparison.CurrentCultureIgnoreCase) ?? false)
                || (reader?.Phone.Contains(term, StringComparison.CurrentCultureIgnoreCase) ?? false);
            return search && (filter == "Hamısı" || filter == state);
        }).ToList();
        var table = new DataTable();
        table.Columns.Add("Id", typeof(Guid)); table.Columns.Add("Kitab", typeof(string)); table.Columns.Add("Oxucu", typeof(string));
        table.Columns.Add("Telefon", typeof(string)); table.Columns.Add("Verilmə", typeof(string)); table.Columns.Add("Son tarix", typeof(string));
        table.Columns.Add("Qaytarılma", typeof(string)); table.Columns.Add("Vəziyyət", typeof(string));
        foreach (var loan in loans)
        {
            var book = _store.FindBook(loan.BookId); var reader = _store.FindReader(loan.ReaderId);
            var state = loan.ReturnedAt.HasValue ? "Qaytarılıb" : loan.DueAt.Date < DateTime.Today ? "Gecikib" : "Borcdadır";
            table.Rows.Add(loan.Id, book?.Title ?? "Silinmiş kitab", reader?.FullName ?? "Silinmiş oxucu", reader?.Phone ?? "—",
                loan.BorrowedAt.ToString("dd.MM.yyyy"), loan.DueAt.ToString("dd.MM.yyyy"), loan.ReturnedAt?.ToString("dd.MM.yyyy") ?? "—", state);
        }
        dgvLoans.DataSource = table;
        if (dgvLoans.Columns["Id"] != null) dgvLoans.Columns["Id"].Visible = false;
        statusLabel.Text = $"{loans.Count} sətir · aktiv borc: {_store.Data.Loans.Count(x => x.ReturnedAt == null)}";
    }

    private void ShowMessage(string text, MessageBoxIcon icon) => MessageBox.Show(this, text, "Kitab ver / qaytar", MessageBoxButtons.OK, icon);
    private sealed record PickerItem(Guid Id, string Label);
}
