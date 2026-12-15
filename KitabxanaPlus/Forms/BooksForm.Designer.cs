#nullable enable
namespace KitabxanaPlus.Forms;

partial class BooksForm
{
    private System.ComponentModel.IContainer? components = null;
    private Panel headerPanel = null!;
    private Label lblPageTitle = null!;
    private Label lblPageSubtitle = null!;
    private Panel editorPanel = null!;
    private Label lblTitle = null!;
    private Label lblAuthor = null!;
    private Label lblCategory = null!;
    private Label lblIsbn = null!;
    private Label lblYear = null!;
    private Label lblCopies = null!;
    private TextBox txtTitle = null!;
    private TextBox txtAuthor = null!;
    private TextBox txtCategory = null!;
    private TextBox txtIsbn = null!;
    private NumericUpDown nudYear = null!;
    private NumericUpDown nudCopies = null!;
    private Button btnAdd = null!;
    private Button btnUpdate = null!;
    private Button btnDelete = null!;
    private Button btnClear = null!;
    private Panel listPanel = null!;
    private Label lblCatalog = null!;
    private TextBox txtSearch = null!;
    private Label lblSearchHint = null!;
    private DataGridView dgvBooks = null!;
    private StatusStrip statusStrip = null!;
    private ToolStripStatusLabel statusLabel = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        headerPanel = new Panel(); lblPageTitle = new Label(); lblPageSubtitle = new Label();
        editorPanel = new Panel(); lblTitle = new Label(); lblAuthor = new Label(); lblCategory = new Label(); lblIsbn = new Label(); lblYear = new Label(); lblCopies = new Label();
        txtTitle = new TextBox(); txtAuthor = new TextBox(); txtCategory = new TextBox(); txtIsbn = new TextBox();
        nudYear = new NumericUpDown(); nudCopies = new NumericUpDown();
        btnAdd = new Button(); btnUpdate = new Button(); btnDelete = new Button(); btnClear = new Button();
        listPanel = new Panel(); lblCatalog = new Label(); txtSearch = new TextBox(); lblSearchHint = new Label(); dgvBooks = new DataGridView();
        statusStrip = new StatusStrip(); statusLabel = new ToolStripStatusLabel();
        ((System.ComponentModel.ISupportInitialize)nudYear).BeginInit(); ((System.ComponentModel.ISupportInitialize)nudCopies).BeginInit(); ((System.ComponentModel.ISupportInitialize)dgvBooks).BeginInit();
        SuspendLayout();

        headerPanel.BackColor = Color.White; headerPanel.Controls.Add(lblPageTitle); headerPanel.Controls.Add(lblPageSubtitle); headerPanel.Dock = DockStyle.Top; headerPanel.Height = 88; headerPanel.Name = "headerPanel";
        lblPageTitle.AutoSize = true; lblPageTitle.Font = new Font("Segoe UI Semibold", 19F); lblPageTitle.ForeColor = Color.FromArgb(28, 43, 62); lblPageTitle.Location = new Point(28, 12); lblPageTitle.Name = "lblPageTitle"; lblPageTitle.Text = "Kitab fondu";
        lblPageSubtitle.AutoSize = true; lblPageSubtitle.Font = new Font("Segoe UI", 9.5F); lblPageSubtitle.ForeColor = Color.FromArgb(112, 128, 145); lblPageSubtitle.Location = new Point(30, 53); lblPageSubtitle.Name = "lblPageSubtitle"; lblPageSubtitle.Text = "Kataloqu idarə edin və kitabların mövcudluğunu izləyin.";

        editorPanel.BackColor = Color.White; editorPanel.BorderStyle = BorderStyle.FixedSingle; editorPanel.Controls.AddRange(new Control[] { lblTitle, lblAuthor, lblCategory, lblIsbn, lblYear, lblCopies, txtTitle, txtAuthor, txtCategory, txtIsbn, nudYear, nudCopies, btnAdd, btnUpdate, btnDelete, btnClear }); editorPanel.Dock = DockStyle.Top; editorPanel.Height = 158; editorPanel.Name = "editorPanel"; editorPanel.Padding = new Padding(14);
        lblTitle.AutoSize = true; lblTitle.Font = new Font("Segoe UI Semibold", 9F); lblTitle.ForeColor = Color.FromArgb(112, 128, 145); lblTitle.Location = new Point(18, 10); lblTitle.Text = "Kitabın adı";
        txtTitle.Font = new Font("Segoe UI", 10F); txtTitle.Location = new Point(18, 34); txtTitle.MaxLength = 150; txtTitle.Name = "txtTitle"; txtTitle.Size = new Size(220, 30); txtTitle.PlaceholderText = "Məsələn, Əli və Nino";
        lblAuthor.AutoSize = true; lblAuthor.Font = new Font("Segoe UI Semibold", 9F); lblAuthor.ForeColor = Color.FromArgb(112, 128, 145); lblAuthor.Location = new Point(250, 10); lblAuthor.Text = "Müəllif";
        txtAuthor.Font = new Font("Segoe UI", 10F); txtAuthor.Location = new Point(250, 34); txtAuthor.MaxLength = 100; txtAuthor.Name = "txtAuthor"; txtAuthor.Size = new Size(185, 30); txtAuthor.PlaceholderText = "Müəllifin adı";
        lblCategory.AutoSize = true; lblCategory.Font = new Font("Segoe UI Semibold", 9F); lblCategory.ForeColor = Color.FromArgb(112, 128, 145); lblCategory.Location = new Point(447, 10); lblCategory.Text = "Kateqoriya";
        txtCategory.Font = new Font("Segoe UI", 10F); txtCategory.Location = new Point(447, 34); txtCategory.MaxLength = 60; txtCategory.Name = "txtCategory"; txtCategory.Size = new Size(145, 30); txtCategory.PlaceholderText = "Roman";
        lblIsbn.AutoSize = true; lblIsbn.Font = new Font("Segoe UI Semibold", 9F); lblIsbn.ForeColor = Color.FromArgb(112, 128, 145); lblIsbn.Location = new Point(604, 10); lblIsbn.Text = "ISBN";
        txtIsbn.Font = new Font("Segoe UI", 10F); txtIsbn.Location = new Point(604, 34); txtIsbn.MaxLength = 30; txtIsbn.Name = "txtIsbn"; txtIsbn.Size = new Size(160, 30); txtIsbn.PlaceholderText = "İstəyə görə";
        lblYear.AutoSize = true; lblYear.Font = new Font("Segoe UI Semibold", 9F); lblYear.ForeColor = Color.FromArgb(112, 128, 145); lblYear.Location = new Point(776, 10); lblYear.Text = "Nəşr ili";
        nudYear.Font = new Font("Segoe UI", 10F); nudYear.Location = new Point(776, 34); nudYear.Maximum = new decimal(new int[] { 2100, 0, 0, 0 }); nudYear.Minimum = new decimal(new int[] { 1000, 0, 0, 0 }); nudYear.Name = "nudYear"; nudYear.Size = new Size(94, 30); nudYear.Value = new decimal(new int[] { 2026, 0, 0, 0 });
        lblCopies.AutoSize = true; lblCopies.Font = new Font("Segoe UI Semibold", 9F); lblCopies.ForeColor = Color.FromArgb(112, 128, 145); lblCopies.Location = new Point(882, 10); lblCopies.Text = "Nüsxə";
        nudCopies.Font = new Font("Segoe UI", 10F); nudCopies.Location = new Point(882, 34); nudCopies.Maximum = new decimal(new int[] { 999, 0, 0, 0 }); nudCopies.Minimum = new decimal(new int[] { 1, 0, 0, 0 }); nudCopies.Name = "nudCopies"; nudCopies.Size = new Size(80, 30); nudCopies.Value = new decimal(new int[] { 1, 0, 0, 0 });
        btnAdd.Location = new Point(18, 91); btnAdd.Name = "btnAdd"; btnAdd.Size = new Size(125, 36); btnAdd.Text = "＋  Əlavə et"; btnAdd.UseVisualStyleBackColor = false; btnAdd.Click += btnAdd_Click;
        btnUpdate.Location = new Point(153, 91); btnUpdate.Name = "btnUpdate"; btnUpdate.Size = new Size(130, 36); btnUpdate.Text = "Dəyişiklik et"; btnUpdate.UseVisualStyleBackColor = false; btnUpdate.Click += btnUpdate_Click;
        btnDelete.Location = new Point(293, 91); btnDelete.Name = "btnDelete"; btnDelete.Size = new Size(80, 36); btnDelete.Text = "Sil"; btnDelete.UseVisualStyleBackColor = false; btnDelete.Click += btnDelete_Click;
        btnClear.Location = new Point(383, 91); btnClear.Name = "btnClear"; btnClear.Size = new Size(95, 36); btnClear.Text = "Təmizlə"; btnClear.UseVisualStyleBackColor = false; btnClear.Click += btnClear_Click;

        listPanel.BackColor = Color.White; listPanel.BorderStyle = BorderStyle.FixedSingle; listPanel.Controls.Add(dgvBooks); listPanel.Controls.Add(lblSearchHint); listPanel.Controls.Add(txtSearch); listPanel.Controls.Add(lblCatalog); listPanel.Dock = DockStyle.Fill; listPanel.Name = "listPanel"; listPanel.Padding = new Padding(14);
        lblCatalog.AutoSize = true; lblCatalog.Font = new Font("Segoe UI Semibold", 12F); lblCatalog.ForeColor = Color.FromArgb(28, 43, 62); lblCatalog.Location = new Point(18, 12); lblCatalog.Text = "Kataloq";
        txtSearch.Font = new Font("Segoe UI", 10F); txtSearch.Location = new Point(18, 42); txtSearch.Name = "txtSearch"; txtSearch.Size = new Size(330, 30); txtSearch.PlaceholderText = "Ad, müəllif və ya kateqoriya..."; txtSearch.TextChanged += txtSearch_TextChanged;
        lblSearchHint.AutoSize = true; lblSearchHint.Font = new Font("Segoe UI", 9F); lblSearchHint.ForeColor = Color.FromArgb(112, 128, 145); lblSearchHint.Location = new Point(365, 49); lblSearchHint.Text = "Seçərək kitab məlumatlarını redaktə edin";
        dgvBooks.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right; dgvBooks.Location = new Point(18, 83); dgvBooks.Name = "dgvBooks"; dgvBooks.Size = new Size(1035, 370); dgvBooks.CellClick += dgvBooks_CellClick;

        statusStrip.Dock = DockStyle.Bottom; statusStrip.Items.AddRange(new ToolStripItem[] { statusLabel }); statusStrip.Name = "statusStrip"; statusStrip.SizingGrip = false;
        statusLabel.Name = "statusLabel"; statusLabel.Text = "Kitab kataloqu";

        AutoScaleDimensions = new SizeF(7F, 15F); AutoScaleMode = AutoScaleMode.Font; BackColor = Color.FromArgb(244, 247, 250);
        ClientSize = new Size(1120, 760); Controls.Add(listPanel); Controls.Add(editorPanel); Controls.Add(headerPanel); Controls.Add(statusStrip);
        MinimumSize = new Size(1080, 680); Name = "BooksForm"; StartPosition = FormStartPosition.CenterParent; Text = "Kitab fondu | Kitabxana+";
        ((System.ComponentModel.ISupportInitialize)nudYear).EndInit(); ((System.ComponentModel.ISupportInitialize)nudCopies).EndInit(); ((System.ComponentModel.ISupportInitialize)dgvBooks).EndInit(); ResumeLayout(false); PerformLayout();
    }
}
