#nullable enable
namespace KitabxanaPlus.Forms;

partial class LoansForm
{
    private System.ComponentModel.IContainer? components = null;
    private Panel headerPanel = null!; private Label lblPageTitle = null!; private Label lblPageSubtitle = null!;
    private Panel editorPanel = null!; private Label lblBook = null!; private Label lblReader = null!; private Label lblDue = null!;
    private ComboBox cboBook = null!; private ComboBox cboReader = null!; private DateTimePicker dtpDue = null!; private Button btnBorrow = null!; private Button btnReturn = null!;
    private Panel listPanel = null!; private Label lblLoanList = null!; private TextBox txtSearch = null!; private ComboBox cboFilter = null!; private Label lblHint = null!; private DataGridView dgvLoans = null!;
    private StatusStrip statusStrip = null!; private ToolStripStatusLabel statusLabel = null!;

    protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

    private void InitializeComponent()
    {
        headerPanel = new Panel();
        lblPageTitle = new Label();
        lblPageSubtitle = new Label();
        editorPanel = new Panel();
        lblBook = new Label();
        lblReader = new Label();
        lblDue = new Label();
        cboBook = new ComboBox();
        cboReader = new ComboBox();
        dtpDue = new DateTimePicker();
        btnBorrow = new Button();
        btnReturn = new Button();
        listPanel = new Panel();
        dgvLoans = new DataGridView();
        lblHint = new Label();
        cboFilter = new ComboBox();
        txtSearch = new TextBox();
        lblLoanList = new Label();
        statusStrip = new StatusStrip();
        statusLabel = new ToolStripStatusLabel();
        headerPanel.SuspendLayout();
        editorPanel.SuspendLayout();
        listPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvLoans).BeginInit();
        statusStrip.SuspendLayout();
        SuspendLayout();
        // 
        // headerPanel
        // 
        headerPanel.BackColor = Color.White;
        headerPanel.Controls.Add(lblPageTitle);
        headerPanel.Controls.Add(lblPageSubtitle);
        headerPanel.Dock = DockStyle.Top;
        headerPanel.Location = new Point(0, 0);
        headerPanel.Margin = new Padding(3, 4, 3, 4);
        headerPanel.Name = "headerPanel";
        headerPanel.Size = new Size(1280, 117);
        headerPanel.TabIndex = 2;
        // 
        // lblPageTitle
        // 
        lblPageTitle.AutoSize = true;
        lblPageTitle.Font = new Font("Segoe UI Semibold", 19F);
        lblPageTitle.ForeColor = Color.FromArgb(28, 43, 62);
        lblPageTitle.Location = new Point(32, 16);
        lblPageTitle.Name = "lblPageTitle";
        lblPageTitle.Size = new Size(274, 45);
        lblPageTitle.TabIndex = 0;
        lblPageTitle.Text = "Kitab ver / qaytar";
        // 
        // lblPageSubtitle
        // 
        lblPageSubtitle.AutoSize = true;
        lblPageSubtitle.Font = new Font("Segoe UI", 9.5F);
        lblPageSubtitle.ForeColor = Color.FromArgb(112, 128, 145);
        lblPageSubtitle.Location = new Point(34, 71);
        lblPageSubtitle.Name = "lblPageSubtitle";
        lblPageSubtitle.Size = new Size(461, 21);
        lblPageSubtitle.TabIndex = 1;
        lblPageSubtitle.Text = "Borc əməliyyatlarını qeyd edin və kitabların qaytarılmasını izləyin.";
        // 
        // editorPanel
        // 
        editorPanel.BackColor = Color.White;
        editorPanel.BorderStyle = BorderStyle.FixedSingle;
        editorPanel.Controls.Add(lblBook);
        editorPanel.Controls.Add(lblReader);
        editorPanel.Controls.Add(lblDue);
        editorPanel.Controls.Add(cboBook);
        editorPanel.Controls.Add(cboReader);
        editorPanel.Controls.Add(dtpDue);
        editorPanel.Controls.Add(btnBorrow);
        editorPanel.Controls.Add(btnReturn);
        editorPanel.Dock = DockStyle.Top;
        editorPanel.Location = new Point(0, 117);
        editorPanel.Margin = new Padding(3, 4, 3, 4);
        editorPanel.Name = "editorPanel";
        editorPanel.Padding = new Padding(16, 19, 16, 19);
        editorPanel.Size = new Size(1280, 210);
        editorPanel.TabIndex = 1;
        // 
        // lblBook
        // 
        lblBook.AutoSize = true;
        lblBook.Font = new Font("Segoe UI Semibold", 9F);
        lblBook.ForeColor = Color.FromArgb(112, 128, 145);
        lblBook.Location = new Point(37, 32);
        lblBook.Name = "lblBook";
        lblBook.Size = new Size(44, 20);
        lblBook.TabIndex = 0;
        lblBook.Text = "Kitab";
        // 
        // lblReader
        // 
        lblReader.AutoSize = true;
        lblReader.Font = new Font("Segoe UI Semibold", 9F);
        lblReader.ForeColor = Color.FromArgb(112, 128, 145);
        lblReader.Location = new Point(497, 32);
        lblReader.Name = "lblReader";
        lblReader.Size = new Size(53, 20);
        lblReader.TabIndex = 1;
        lblReader.Text = "Oxucu";
        // 
        // lblDue
        // 
        lblDue.AutoSize = true;
        lblDue.Font = new Font("Segoe UI Semibold", 9F);
        lblDue.ForeColor = Color.FromArgb(112, 128, 145);
        lblDue.Location = new Point(861, 32);
        lblDue.Name = "lblDue";
        lblDue.Size = new Size(123, 20);
        lblDue.TabIndex = 2;
        lblDue.Text = "Qaytarılma tarixi";
        // 
        // cboBook
        // 
        cboBook.DropDownStyle = ComboBoxStyle.DropDownList;
        cboBook.Font = new Font("Segoe UI", 10F);
        cboBook.FormattingEnabled = true;
        cboBook.Location = new Point(21, 45);
        cboBook.Margin = new Padding(3, 4, 3, 4);
        cboBook.Name = "cboBook";
        cboBook.Size = new Size(439, 31);
        cboBook.TabIndex = 3;
        // 
        // cboReader
        // 
        cboReader.DropDownStyle = ComboBoxStyle.DropDownList;
        cboReader.Font = new Font("Segoe UI", 10F);
        cboReader.FormattingEnabled = true;
        cboReader.Location = new Point(481, 45);
        cboReader.Margin = new Padding(3, 4, 3, 4);
        cboReader.Name = "cboReader";
        cboReader.Size = new Size(342, 31);
        cboReader.TabIndex = 4;
        // 
        // dtpDue
        // 
        dtpDue.Font = new Font("Segoe UI", 10F);
        dtpDue.Format = DateTimePickerFormat.Short;
        dtpDue.Location = new Point(845, 45);
        dtpDue.Margin = new Padding(3, 4, 3, 4);
        dtpDue.MaxDate = new DateTime(2028, 12, 15, 0, 0, 0, 0);
        dtpDue.MinDate = new DateTime(2026, 12, 15, 0, 0, 0, 0);
        dtpDue.Name = "dtpDue";
        dtpDue.Size = new Size(194, 30);
        dtpDue.TabIndex = 5;
        dtpDue.Value = new DateTime(2026, 12, 29, 0, 0, 0, 0);
        // 
        // btnBorrow
        // 
        btnBorrow.Location = new Point(21, 121);
        btnBorrow.Margin = new Padding(3, 4, 3, 4);
        btnBorrow.Name = "btnBorrow";
        btnBorrow.Size = new Size(166, 48);
        btnBorrow.TabIndex = 6;
        btnBorrow.Text = "↗  Kitabı ver";
        btnBorrow.UseVisualStyleBackColor = false;
        btnBorrow.Click += btnBorrow_Click;
        // 
        // btnReturn
        // 
        btnReturn.Location = new Point(198, 121);
        btnReturn.Margin = new Padding(3, 4, 3, 4);
        btnReturn.Name = "btnReturn";
        btnReturn.Size = new Size(160, 48);
        btnReturn.TabIndex = 7;
        btnReturn.Text = "✓  Qaytarıldı";
        btnReturn.UseVisualStyleBackColor = false;
        btnReturn.Click += btnReturn_Click;
        // 
        // listPanel
        // 
        listPanel.BackColor = Color.White;
        listPanel.BorderStyle = BorderStyle.FixedSingle;
        listPanel.Controls.Add(dgvLoans);
        listPanel.Controls.Add(lblHint);
        listPanel.Controls.Add(cboFilter);
        listPanel.Controls.Add(txtSearch);
        listPanel.Controls.Add(lblLoanList);
        listPanel.Dock = DockStyle.Fill;
        listPanel.Location = new Point(0, 327);
        listPanel.Margin = new Padding(3, 4, 3, 4);
        listPanel.Name = "listPanel";
        listPanel.Padding = new Padding(16, 19, 16, 19);
        listPanel.Size = new Size(1280, 660);
        listPanel.TabIndex = 0;
        // 
        // dgvLoans
        // 
        dgvLoans.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvLoans.ColumnHeadersHeight = 29;
        dgvLoans.Location = new Point(37, 129);
        dgvLoans.Margin = new Padding(3, 4, 3, 4);
        dgvLoans.Name = "dgvLoans";
        dgvLoans.RowHeadersWidth = 51;
        dgvLoans.Size = new Size(2203, 983);
        dgvLoans.TabIndex = 0;
        dgvLoans.CellClick += dgvLoans_CellClick;
        // 
        // lblHint
        // 
        lblHint.AutoSize = true;
        lblHint.Font = new Font("Segoe UI", 9F);
        lblHint.ForeColor = Color.FromArgb(112, 128, 145);
        lblHint.Location = new Point(631, 96);
        lblHint.Name = "lblHint";
        lblHint.Size = new Size(222, 20);
        lblHint.TabIndex = 1;
        lblHint.Text = "Qaytarmaq üçün aktiv sətri seçin";
        // 
        // cboFilter
        // 
        cboFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        cboFilter.Font = new Font("Segoe UI", 9.5F);
        cboFilter.Items.AddRange(new object[] { "Hamısı", "Borcdadır", "Gecikib", "Qaytarılıb" });
        cboFilter.Location = new Point(417, 57);
        cboFilter.Margin = new Padding(3, 4, 3, 4);
        cboFilter.Name = "cboFilter";
        cboFilter.Size = new Size(177, 29);
        cboFilter.TabIndex = 2;
        cboFilter.SelectedIndexChanged += cboFilter_SelectedIndexChanged;
        // 
        // txtSearch
        // 
        txtSearch.Font = new Font("Segoe UI", 10F);
        txtSearch.Location = new Point(21, 56);
        txtSearch.Margin = new Padding(3, 4, 3, 4);
        txtSearch.Name = "txtSearch";
        txtSearch.PlaceholderText = "Kitab, oxucu və ya telefon...";
        txtSearch.Size = new Size(377, 30);
        txtSearch.TabIndex = 3;
        txtSearch.TextChanged += txtSearch_TextChanged;
        // 
        // lblLoanList
        // 
        lblLoanList.AutoSize = true;
        lblLoanList.Font = new Font("Segoe UI Semibold", 12F);
        lblLoanList.ForeColor = Color.FromArgb(28, 43, 62);
        lblLoanList.Location = new Point(19, 19);
        lblLoanList.Name = "lblLoanList";
        lblLoanList.Size = new Size(114, 28);
        lblLoanList.TabIndex = 4;
        lblLoanList.Text = "Borc jurnalı";
        // 
        // statusStrip
        // 
        statusStrip.ImageScalingSize = new Size(20, 20);
        statusStrip.Items.AddRange(new ToolStripItem[] { statusLabel });
        statusStrip.Location = new Point(0, 987);
        statusStrip.Name = "statusStrip";
        statusStrip.Padding = new Padding(1, 0, 16, 0);
        statusStrip.Size = new Size(1280, 26);
        statusStrip.SizingGrip = false;
        statusStrip.TabIndex = 3;
        // 
        // statusLabel
        // 
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(84, 20);
        statusLabel.Text = "Borc jurnalı";
        // 
        // LoansForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 247, 250);
        ClientSize = new Size(1280, 1013);
        Controls.Add(listPanel);
        Controls.Add(editorPanel);
        Controls.Add(headerPanel);
        Controls.Add(statusStrip);
        Margin = new Padding(3, 4, 3, 4);
        MinimumSize = new Size(1232, 891);
        Name = "LoansForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Kitab ver / qaytar | Kitabxana+";
        headerPanel.ResumeLayout(false);
        headerPanel.PerformLayout();
        editorPanel.ResumeLayout(false);
        editorPanel.PerformLayout();
        listPanel.ResumeLayout(false);
        listPanel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvLoans).EndInit();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
