using System.Data;
using System.Net.Mail;

namespace KitabxanaPlus.Forms;

public partial class MembersForm : Form
{
    private LibraryStore? _store;
    private Guid? _selectedId;

    public MembersForm()
    {
        InitializeComponent();
        UiTheme.StyleGrid(dgvReaders);
        UiTheme.StyleButton(btnAdd, primary: true);
        UiTheme.StyleButton(btnUpdate);
        UiTheme.StyleButton(btnDelete, danger: true);
        UiTheme.StyleButton(btnClear);
    }

    public MembersForm(LibraryStore store) : this()
    {
        _store = store;
        RefreshReaders();
    }

    private bool ValidateInput()
    {
        if (txtName.Text.Trim().Length < 3 || string.IsNullOrWhiteSpace(txtPhone.Text))
        {
            ShowMessage("Oxucunun tam adını və telefon nömrəsini daxil edin.", MessageBoxIcon.Warning);
            return false;
        }
        if (txtName.Text.Trim().Length > 100 || txtPhone.Text.Trim().Length > 40 || txtEmail.Text.Trim().Length > 120)
        {
            ShowMessage("Daxil edilən məlumatlardan biri çox uzundur.", MessageBoxIcon.Warning);
            return false;
        }
        if (!string.IsNullOrWhiteSpace(txtEmail.Text))
        {
            try { _ = new MailAddress(txtEmail.Text.Trim()); }
            catch { ShowMessage("E-poçt ünvanının formatını yoxlayın.", MessageBoxIcon.Warning); return false; }
        }
        return true;
    }

    private Reader ReadInput(Guid? id = null) => new()
    {
        Id = id ?? Guid.NewGuid(), FullName = txtName.Text.Trim(), Phone = txtPhone.Text.Trim(), Email = txtEmail.Text.Trim()
    };

    private void btnAdd_Click(object? sender, EventArgs e)
    {
        if (_store == null || !ValidateInput()) return;
        try
        {
            _store.AddReader(ReadInput());
            ClearInputs(); RefreshReaders();
            ShowMessage("Oxucu qeydiyyata alındı.", MessageBoxIcon.Information);
        }
        catch (Exception ex) { ShowMessage(ex.Message, MessageBoxIcon.Warning); }
    }

    private void btnUpdate_Click(object? sender, EventArgs e)
    {
        if (_store == null) return;
        if (_selectedId == null) { ShowMessage("Dəyişmək üçün siyahıdan oxucu seçin.", MessageBoxIcon.Warning); return; }
        if (!ValidateInput()) return;
        try
        {
            _store.UpdateReader(ReadInput(_selectedId)); RefreshReaders();
            ShowMessage("Oxucu məlumatları yeniləndi.", MessageBoxIcon.Information);
        }
        catch (Exception ex) { ShowMessage(ex.Message, MessageBoxIcon.Warning); }
    }

    private void btnDelete_Click(object? sender, EventArgs e)
    {
        if (_store == null || _selectedId == null) { ShowMessage("Silmək üçün siyahıdan oxucu seçin.", MessageBoxIcon.Warning); return; }
        if (MessageBox.Show(this, "Seçilmiş oxucunu silmək istəyirsiniz?", "Təsdiq", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try
        {
            _store.DeleteReader(_selectedId.Value); ClearInputs(); RefreshReaders();
            ShowMessage("Oxucu silindi.", MessageBoxIcon.Information);
        }
        catch (Exception ex) { ShowMessage(ex.Message, MessageBoxIcon.Warning); }
    }

    private void btnClear_Click(object? sender, EventArgs e) => ClearInputs();
    private void txtSearch_TextChanged(object? sender, EventArgs e) => RefreshReaders();

    private void dgvReaders_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (_store == null || e.RowIndex < 0 || dgvReaders.Rows[e.RowIndex].Cells["Id"].Value is not Guid id) return;
        var reader = _store.FindReader(id);
        if (reader == null) return;
        _selectedId = id; txtName.Text = reader.FullName; txtPhone.Text = reader.Phone; txtEmail.Text = reader.Email;
        statusLabel.Text = "Seçildi: " + reader.FullName;
    }

    private void RefreshReaders()
    {
        if (_store == null) return;
        var term = txtSearch.Text.Trim();
        var readers = _store.Data.Readers.Where(x => string.IsNullOrEmpty(term)
            || x.FullName.Contains(term, StringComparison.CurrentCultureIgnoreCase)
            || x.Phone.Contains(term, StringComparison.CurrentCultureIgnoreCase)
            || x.Email.Contains(term, StringComparison.CurrentCultureIgnoreCase)).OrderBy(x => x.FullName).ToList();
        var table = new DataTable();
        table.Columns.Add("Id", typeof(Guid)); table.Columns.Add("Ad və soyad", typeof(string));
        table.Columns.Add("Telefon", typeof(string)); table.Columns.Add("E-poçt", typeof(string));
        table.Columns.Add("Qeydiyyat", typeof(string)); table.Columns.Add("Aktiv borc", typeof(int));
        foreach (var reader in readers)
            table.Rows.Add(reader.Id, reader.FullName, reader.Phone, reader.Email, reader.RegisteredAt.ToString("dd.MM.yyyy"), _store.Data.Loans.Count(x => x.ReaderId == reader.Id && x.ReturnedAt == null));
        dgvReaders.DataSource = table;
        if (dgvReaders.Columns["Id"] != null) dgvReaders.Columns["Id"].Visible = false;
        statusLabel.Text = $"Qeydiyyatda {readers.Count} oxucu var.";
    }

    private void ClearInputs() { _selectedId = null; txtName.Clear(); txtPhone.Clear(); txtEmail.Clear(); txtName.Focus(); }
    private void ShowMessage(string text, MessageBoxIcon icon) => MessageBox.Show(this, text, "Oxucu qeydiyyatı", MessageBoxButtons.OK, icon);
}
