using System.Data;

namespace KitabxanaPlus.Forms;

public partial class BooksForm : Form
{
    private LibraryStore? _store;
    private Guid? _selectedId;

    public BooksForm()
    {
        InitializeComponent();
        UiTheme.StyleGrid(dgvBooks);
        UiTheme.StyleButton(btnAdd, primary: true);
        UiTheme.StyleButton(btnUpdate);
        UiTheme.StyleButton(btnDelete, danger: true);
        UiTheme.StyleButton(btnClear);
    }

    public BooksForm(LibraryStore store) : this()
    {
        _store = store;
        RefreshBooks();
    }

    private bool ValidateInput()
    {
        if (string.IsNullOrWhiteSpace(txtTitle.Text) || string.IsNullOrWhiteSpace(txtAuthor.Text) || string.IsNullOrWhiteSpace(txtCategory.Text))
        {
            ShowMessage("Kitabın adını, müəllifini və kateqoriyasını doldurun.", MessageBoxIcon.Warning);
            return false;
        }
        if (txtTitle.Text.Trim().Length > 150 || txtAuthor.Text.Trim().Length > 100 || txtCategory.Text.Trim().Length > 60 || txtIsbn.Text.Trim().Length > 30)
        {
            ShowMessage("Mətn sahələrindən biri icazə verilən uzunluğu keçib.", MessageBoxIcon.Warning);
            return false;
        }
        return true;
    }

    private Book ReadInput(Guid? id = null) => new()
    {
        Id = id ?? Guid.NewGuid(),
        Title = txtTitle.Text.Trim(),
        Author = txtAuthor.Text.Trim(),
        Category = txtCategory.Text.Trim(),
        Isbn = txtIsbn.Text.Trim(),
        Year = (int)nudYear.Value,
        Copies = (int)nudCopies.Value
    };

    private void btnAdd_Click(object? sender, EventArgs e)
    {
        if (_store == null || !ValidateInput()) return;
        try
        {
            _store.AddBook(ReadInput());
            ClearInputs();
            RefreshBooks();
            ShowMessage("Kitab kataloqa əlavə edildi.", MessageBoxIcon.Information);
        }
        catch (Exception ex) { ShowMessage(ex.Message, MessageBoxIcon.Warning); }
    }

    private void btnUpdate_Click(object? sender, EventArgs e)
    {
        if (_store == null || !ValidateInput()) return;
        if (_selectedId == null) { ShowMessage("Dəyişmək üçün siyahıdan kitab seçin.", MessageBoxIcon.Warning); return; }
        try
        {
            _store.UpdateBook(ReadInput(_selectedId));
            RefreshBooks();
            SetStatus("Kitab məlumatları yeniləndi.");
            ShowMessage("Kitab məlumatları yeniləndi.", MessageBoxIcon.Information);
        }
        catch (Exception ex) { ShowMessage(ex.Message, MessageBoxIcon.Warning); }
    }

    private void btnDelete_Click(object? sender, EventArgs e)
    {
        if (_store == null || _selectedId == null) { ShowMessage("Silmək üçün siyahıdan kitab seçin.", MessageBoxIcon.Warning); return; }
        if (MessageBox.Show(this, "Seçilmiş kitabı silmək istəyirsiniz?", "Təsdiq", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try
        {
            _store.DeleteBook(_selectedId.Value);
            ClearInputs();
            RefreshBooks();
            ShowMessage("Kitab silindi.", MessageBoxIcon.Information);
        }
        catch (Exception ex) { ShowMessage(ex.Message, MessageBoxIcon.Warning); }
    }

    private void btnClear_Click(object? sender, EventArgs e) => ClearInputs();
    private void txtSearch_TextChanged(object? sender, EventArgs e) => RefreshBooks();

    private void dgvBooks_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (_store == null || e.RowIndex < 0 || dgvBooks.Rows[e.RowIndex].Cells["Id"].Value is not Guid id) return;
        var book = _store.FindBook(id);
        if (book == null) return;
        _selectedId = id;
        txtTitle.Text = book.Title;
        txtAuthor.Text = book.Author;
        txtCategory.Text = book.Category;
        txtIsbn.Text = book.Isbn;
        nudYear.Value = Math.Clamp(book.Year, (int)nudYear.Minimum, (int)nudYear.Maximum);
        nudCopies.Value = Math.Clamp(book.Copies, (int)nudCopies.Minimum, (int)nudCopies.Maximum);
        SetStatus("Seçildi: " + book.Title);
    }

    private void RefreshBooks()
    {
        if (_store == null) return;
        var term = txtSearch.Text.Trim();
        var books = _store.Data.Books.Where(x => string.IsNullOrEmpty(term)
            || x.Title.Contains(term, StringComparison.CurrentCultureIgnoreCase)
            || x.Author.Contains(term, StringComparison.CurrentCultureIgnoreCase)
            || x.Category.Contains(term, StringComparison.CurrentCultureIgnoreCase)).OrderBy(x => x.Title).ToList();
        var table = new DataTable();
        table.Columns.Add("Id", typeof(Guid));
        table.Columns.Add("Kitabın adı", typeof(string));
        table.Columns.Add("Müəllif", typeof(string));
        table.Columns.Add("Kateqoriya", typeof(string));
        table.Columns.Add("İl", typeof(int));
        table.Columns.Add("ISBN", typeof(string));
        table.Columns.Add("Mövcud / cəmi", typeof(string));
        foreach (var book in books) table.Rows.Add(book.Id, book.Title, book.Author, book.Category, book.Year, book.Isbn, $"{_store.AvailableCopies(book)} / {book.Copies}");
        dgvBooks.DataSource = table;
        if (dgvBooks.Columns["Id"] != null) dgvBooks.Columns["Id"].Visible = false;
        SetStatus($"{books.Count} nəticə · ümumi nüsxə: {_store.Data.Books.Sum(x => x.Copies)}");
    }

    private void ClearInputs()
    {
        _selectedId = null;
        txtTitle.Clear(); txtAuthor.Clear(); txtCategory.Clear(); txtIsbn.Clear();
        nudYear.Value = DateTime.Today.Year; nudCopies.Value = 1;
        txtTitle.Focus();
    }

    private void SetStatus(string text) => statusLabel.Text = text;
    private void ShowMessage(string text, MessageBoxIcon icon) => MessageBox.Show(this, text, "Kitab fondu", MessageBoxButtons.OK, icon);
}
