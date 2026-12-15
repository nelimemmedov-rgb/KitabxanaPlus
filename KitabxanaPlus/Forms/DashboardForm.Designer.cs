#nullable enable
namespace KitabxanaPlus.Forms;

partial class DashboardForm
{
    private System.ComponentModel.IContainer? components = null;
    private TableLayoutPanel rootLayout = null!; private Panel sidebarPanel = null!; private Panel contentPanel = null!;
    private Label lblBrand = null!; private Label lblBrandSub = null!; private Label lblNavSection = null!;
    private Button btnNavHome = null!; private Button btnNavBooks = null!; private Button btnNavReaders = null!; private Button btnNavLoans = null!; private Button btnNavReports = null!;
    private Label lblSidebarNote = null!; private Panel headerPanel = null!; private Label lblPageTitle = null!; private Label lblDate = null!; private Label lblSystemBadge = null!;
    private TableLayoutPanel bodyLayout = null!; private TableLayoutPanel statsGrid = null!; private TableLayoutPanel lowerGrid = null!;
    private Panel cardBooks = null!; private Panel cardReaders = null!; private Panel cardLoans = null!; private Panel cardLate = null!;
    private Label lblBooksCaption = null!; private Label lblReadersCaption = null!; private Label lblLoansCaption = null!; private Label lblLateCaption = null!;
    private Label lblBookCopies = null!; private Label lblReaderCount = null!; private Label lblActiveLoans = null!; private Label lblOverdue = null!;
    private Panel activityPanel = null!; private Label lblRecentTitle = null!; private Label lblRecentSubtitle = null!; private DataGridView dgvRecent = null!;
    private Panel quickPanel = null!; private Label lblQuickTitle = null!; private Label lblQuickSubtitle = null!; private Button btnQuickBooks = null!; private Button btnQuickReaders = null!; private Button btnQuickLoans = null!;
    private StatusStrip statusStrip = null!; private ToolStripStatusLabel statusLabel = null!;

    protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

    private void InitializeComponent()
    {
        rootLayout = new TableLayoutPanel();
        sidebarPanel = new Panel();
        lblBrand = new Label();
        lblBrandSub = new Label();
        lblNavSection = new Label();
        btnNavHome = new Button();
        btnNavBooks = new Button();
        btnNavReaders = new Button();
        btnNavLoans = new Button();
        btnNavReports = new Button();
        lblSidebarNote = new Label();
        contentPanel = new Panel();
        bodyLayout = new TableLayoutPanel();
        statsGrid = new TableLayoutPanel();
        cardBooks = new Panel();
        lblBookCopies = new Label();
        lblBooksCaption = new Label();
        cardReaders = new Panel();
        lblReaderCount = new Label();
        lblReadersCaption = new Label();
        cardLoans = new Panel();
        lblActiveLoans = new Label();
        lblLoansCaption = new Label();
        cardLate = new Panel();
        lblOverdue = new Label();
        lblLateCaption = new Label();
        lowerGrid = new TableLayoutPanel();
        activityPanel = new Panel();
        dgvRecent = new DataGridView();
        lblRecentSubtitle = new Label();
        lblRecentTitle = new Label();
        quickPanel = new Panel();
        lblQuickTitle = new Label();
        lblQuickSubtitle = new Label();
        btnQuickBooks = new Button();
        btnQuickReaders = new Button();
        btnQuickLoans = new Button();
        headerPanel = new Panel();
        lblPageTitle = new Label();
        lblDate = new Label();
        lblSystemBadge = new Label();
        statusStrip = new StatusStrip();
        statusLabel = new ToolStripStatusLabel();
        rootLayout.SuspendLayout();
        sidebarPanel.SuspendLayout();
        contentPanel.SuspendLayout();
        bodyLayout.SuspendLayout();
        statsGrid.SuspendLayout();
        cardBooks.SuspendLayout();
        cardReaders.SuspendLayout();
        cardLoans.SuspendLayout();
        cardLate.SuspendLayout();
        lowerGrid.SuspendLayout();
        activityPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvRecent).BeginInit();
        quickPanel.SuspendLayout();
        headerPanel.SuspendLayout();
        statusStrip.SuspendLayout();
        SuspendLayout();
        // 
        // rootLayout
        // 
        rootLayout.ColumnCount = 2;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 251F));
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.Controls.Add(sidebarPanel, 0, 0);
        rootLayout.Controls.Add(contentPanel, 1, 0);
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Location = new Point(0, 0);
        rootLayout.Margin = new Padding(3, 4, 3, 4);
        rootLayout.Name = "rootLayout";
        rootLayout.RowCount = 1;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.Size = new Size(1440, 1055);
        rootLayout.TabIndex = 0;
        // 
        // sidebarPanel
        // 
        sidebarPanel.BackColor = Color.FromArgb(28, 43, 62);
        sidebarPanel.Controls.Add(lblBrand);
        sidebarPanel.Controls.Add(lblBrandSub);
        sidebarPanel.Controls.Add(lblNavSection);
        sidebarPanel.Controls.Add(btnNavHome);
        sidebarPanel.Controls.Add(btnNavBooks);
        sidebarPanel.Controls.Add(btnNavReaders);
        sidebarPanel.Controls.Add(btnNavLoans);
        sidebarPanel.Controls.Add(btnNavReports);
        sidebarPanel.Controls.Add(lblSidebarNote);
        sidebarPanel.Dock = DockStyle.Fill;
        sidebarPanel.Location = new Point(3, 4);
        sidebarPanel.Margin = new Padding(3, 4, 3, 4);
        sidebarPanel.Name = "sidebarPanel";
        sidebarPanel.Size = new Size(245, 1047);
        sidebarPanel.TabIndex = 0;
        // 
        // lblBrand
        // 
        lblBrand.AutoSize = true;
        lblBrand.Font = new Font("Segoe UI Semibold", 16F);
        lblBrand.ForeColor = Color.White;
        lblBrand.Location = new Point(24, 40);
        lblBrand.Name = "lblBrand";
        lblBrand.Size = new Size(158, 37);
        lblBrand.TabIndex = 0;
        lblBrand.Text = "Kitabxana+";
        lblBrand.Click += lblBrand_Click;
        // 
        // lblBrandSub
        // 
        lblBrandSub.AutoSize = true;
        lblBrandSub.Font = new Font("Segoe UI Semibold", 7.5F);
        lblBrandSub.ForeColor = Color.FromArgb(178, 195, 207);
        lblBrandSub.Location = new Point(29, 85);
        lblBrandSub.Name = "lblBrandSub";
        lblBrandSub.Size = new Size(136, 17);
        lblBrandSub.TabIndex = 1;
        lblBrandSub.Text = "İDARƏETMƏ SİSTEMİ";
        lblBrandSub.Click += lblBrandSub_Click;
        // 
        // lblNavSection
        // 
        lblNavSection.AutoSize = true;
        lblNavSection.Font = new Font("Segoe UI Semibold", 8F);
        lblNavSection.ForeColor = Color.FromArgb(150, 170, 186);
        lblNavSection.Location = new Point(25, 159);
        lblNavSection.Name = "lblNavSection";
        lblNavSection.Size = new Size(76, 19);
        lblNavSection.TabIndex = 2;
        lblNavSection.Text = "İŞ MASASI";
        // 
        // btnNavHome
        // 
        btnNavHome.Location = new Point(16, 195);
        btnNavHome.Margin = new Padding(3, 4, 3, 4);
        btnNavHome.Name = "btnNavHome";
        btnNavHome.Size = new Size(219, 56);
        btnNavHome.TabIndex = 3;
        btnNavHome.Text = "⌂    İcmal";
        btnNavHome.TextAlign = ContentAlignment.MiddleLeft;
        btnNavHome.UseVisualStyleBackColor = false;
        btnNavHome.Click += btnNavHome_Click;
        // 
        // btnNavBooks
        // 
        btnNavBooks.Location = new Point(16, 263);
        btnNavBooks.Margin = new Padding(3, 4, 3, 4);
        btnNavBooks.Name = "btnNavBooks";
        btnNavBooks.Size = new Size(219, 56);
        btnNavBooks.TabIndex = 4;
        btnNavBooks.Text = "▤    Kitab fondu";
        btnNavBooks.TextAlign = ContentAlignment.MiddleLeft;
        btnNavBooks.UseVisualStyleBackColor = false;
        btnNavBooks.Click += btnNavBooks_Click;
        // 
        // btnNavReaders
        // 
        btnNavReaders.Location = new Point(16, 331);
        btnNavReaders.Margin = new Padding(3, 4, 3, 4);
        btnNavReaders.Name = "btnNavReaders";
        btnNavReaders.Size = new Size(219, 56);
        btnNavReaders.TabIndex = 5;
        btnNavReaders.Text = "♙    Oxucular";
        btnNavReaders.TextAlign = ContentAlignment.MiddleLeft;
        btnNavReaders.UseVisualStyleBackColor = false;
        btnNavReaders.Click += btnNavReaders_Click;
        // 
        // btnNavLoans
        // 
        btnNavLoans.Location = new Point(16, 399);
        btnNavLoans.Margin = new Padding(3, 4, 3, 4);
        btnNavLoans.Name = "btnNavLoans";
        btnNavLoans.Size = new Size(219, 56);
        btnNavLoans.TabIndex = 6;
        btnNavLoans.Text = "↔    Verilmiş kitablar";
        btnNavLoans.TextAlign = ContentAlignment.MiddleLeft;
        btnNavLoans.UseVisualStyleBackColor = false;
        btnNavLoans.Click += btnNavLoans_Click;
        // 
        // btnNavReports
        // 
        btnNavReports.Location = new Point(16, 467);
        btnNavReports.Margin = new Padding(3, 4, 3, 4);
        btnNavReports.Name = "btnNavReports";
        btnNavReports.Size = new Size(219, 56);
        btnNavReports.TabIndex = 7;
        btnNavReports.Text = "▦    Hesabatlar";
        btnNavReports.TextAlign = ContentAlignment.MiddleLeft;
        btnNavReports.UseVisualStyleBackColor = false;
        btnNavReports.Click += btnNavReports_Click;
        // 
        // lblSidebarNote
        // 
        lblSidebarNote.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblSidebarNote.Font = new Font("Segoe UI", 9F);
        lblSidebarNote.ForeColor = Color.FromArgb(177, 198, 207);
        lblSidebarNote.Location = new Point(23, 1874);
        lblSidebarNote.Name = "lblSidebarNote";
        lblSidebarNote.Size = new Size(217, 56);
        lblSidebarNote.TabIndex = 8;
        lblSidebarNote.Text = "●  Məlumatlar saxlanılır\r\n    bu kompüterdə";
        // 
        // contentPanel
        // 
        contentPanel.BackColor = Color.FromArgb(244, 247, 250);
        contentPanel.Controls.Add(bodyLayout);
        contentPanel.Controls.Add(headerPanel);
        contentPanel.Controls.Add(statusStrip);
        contentPanel.Dock = DockStyle.Fill;
        contentPanel.Location = new Point(254, 4);
        contentPanel.Margin = new Padding(3, 4, 3, 4);
        contentPanel.Name = "contentPanel";
        contentPanel.Size = new Size(1183, 1047);
        contentPanel.TabIndex = 1;
        // 
        // bodyLayout
        // 
        bodyLayout.ColumnCount = 1;
        bodyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        bodyLayout.Controls.Add(statsGrid, 0, 0);
        bodyLayout.Controls.Add(lowerGrid, 0, 1);
        bodyLayout.Dock = DockStyle.Fill;
        bodyLayout.Location = new Point(0, 117);
        bodyLayout.Margin = new Padding(3, 4, 3, 4);
        bodyLayout.Name = "bodyLayout";
        bodyLayout.Padding = new Padding(25, 24, 25, 24);
        bodyLayout.RowCount = 2;
        bodyLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 197F));
        bodyLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        bodyLayout.Size = new Size(1183, 904);
        bodyLayout.TabIndex = 0;
        // 
        // statsGrid
        // 
        statsGrid.ColumnCount = 4;
        statsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        statsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        statsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        statsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        statsGrid.Controls.Add(cardBooks, 0, 0);
        statsGrid.Controls.Add(cardReaders, 1, 0);
        statsGrid.Controls.Add(cardLoans, 2, 0);
        statsGrid.Controls.Add(cardLate, 3, 0);
        statsGrid.Dock = DockStyle.Fill;
        statsGrid.Location = new Point(28, 28);
        statsGrid.Margin = new Padding(3, 4, 3, 4);
        statsGrid.Name = "statsGrid";
        statsGrid.RowCount = 1;
        statsGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        statsGrid.Size = new Size(1127, 189);
        statsGrid.TabIndex = 0;
        // 
        // cardBooks
        // 
        cardBooks.BackColor = Color.White;
        cardBooks.BorderStyle = BorderStyle.FixedSingle;
        cardBooks.Controls.Add(lblBookCopies);
        cardBooks.Controls.Add(lblBooksCaption);
        cardBooks.Dock = DockStyle.Fill;
        cardBooks.Location = new Point(0, 0);
        cardBooks.Margin = new Padding(0, 0, 9, 0);
        cardBooks.Name = "cardBooks";
        cardBooks.Padding = new Padding(16, 19, 16, 19);
        cardBooks.Size = new Size(272, 189);
        cardBooks.TabIndex = 0;
        // 
        // lblBookCopies
        // 
        lblBookCopies.AutoSize = true;
        lblBookCopies.Font = new Font("Segoe UI Semibold", 24F);
        lblBookCopies.ForeColor = Color.FromArgb(28, 43, 62);
        lblBookCopies.Location = new Point(15, 57);
        lblBookCopies.Name = "lblBookCopies";
        lblBookCopies.Size = new Size(45, 54);
        lblBookCopies.TabIndex = 0;
        lblBookCopies.Text = "0";
        // 
        // lblBooksCaption
        // 
        lblBooksCaption.AutoSize = true;
        lblBooksCaption.Font = new Font("Segoe UI Semibold", 8F);
        lblBooksCaption.ForeColor = Color.FromArgb(112, 128, 145);
        lblBooksCaption.Location = new Point(15, 19);
        lblBooksCaption.Name = "lblBooksCaption";
        lblBooksCaption.Size = new Size(128, 19);
        lblBooksCaption.TabIndex = 1;
        lblBooksCaption.Text = "KİTAB NÜSXƏLƏRİ";
        // 
        // cardReaders
        // 
        cardReaders.BackColor = Color.White;
        cardReaders.BorderStyle = BorderStyle.FixedSingle;
        cardReaders.Controls.Add(lblReaderCount);
        cardReaders.Controls.Add(lblReadersCaption);
        cardReaders.Dock = DockStyle.Fill;
        cardReaders.Location = new Point(290, 0);
        cardReaders.Margin = new Padding(9, 0, 9, 0);
        cardReaders.Name = "cardReaders";
        cardReaders.Padding = new Padding(16, 19, 16, 19);
        cardReaders.Size = new Size(263, 189);
        cardReaders.TabIndex = 1;
        // 
        // lblReaderCount
        // 
        lblReaderCount.AutoSize = true;
        lblReaderCount.Font = new Font("Segoe UI Semibold", 24F);
        lblReaderCount.ForeColor = Color.FromArgb(28, 43, 62);
        lblReaderCount.Location = new Point(15, 57);
        lblReaderCount.Name = "lblReaderCount";
        lblReaderCount.Size = new Size(45, 54);
        lblReaderCount.TabIndex = 0;
        lblReaderCount.Text = "0";
        // 
        // lblReadersCaption
        // 
        lblReadersCaption.AutoSize = true;
        lblReadersCaption.Font = new Font("Segoe UI Semibold", 8F);
        lblReadersCaption.ForeColor = Color.FromArgb(112, 128, 145);
        lblReadersCaption.Location = new Point(15, 19);
        lblReadersCaption.Name = "lblReadersCaption";
        lblReadersCaption.Size = new Size(141, 19);
        lblReadersCaption.TabIndex = 1;
        lblReadersCaption.Text = "QEYDİYYATDA OLAN";
        // 
        // cardLoans
        // 
        cardLoans.BackColor = Color.White;
        cardLoans.BorderStyle = BorderStyle.FixedSingle;
        cardLoans.Controls.Add(lblActiveLoans);
        cardLoans.Controls.Add(lblLoansCaption);
        cardLoans.Dock = DockStyle.Fill;
        cardLoans.Location = new Point(571, 0);
        cardLoans.Margin = new Padding(9, 0, 9, 0);
        cardLoans.Name = "cardLoans";
        cardLoans.Padding = new Padding(16, 19, 16, 19);
        cardLoans.Size = new Size(263, 189);
        cardLoans.TabIndex = 2;
        // 
        // lblActiveLoans
        // 
        lblActiveLoans.AutoSize = true;
        lblActiveLoans.Font = new Font("Segoe UI Semibold", 24F);
        lblActiveLoans.ForeColor = Color.FromArgb(28, 43, 62);
        lblActiveLoans.Location = new Point(15, 57);
        lblActiveLoans.Name = "lblActiveLoans";
        lblActiveLoans.Size = new Size(45, 54);
        lblActiveLoans.TabIndex = 0;
        lblActiveLoans.Text = "0";
        // 
        // lblLoansCaption
        // 
        lblLoansCaption.AutoSize = true;
        lblLoansCaption.Font = new Font("Segoe UI Semibold", 8F);
        lblLoansCaption.ForeColor = Color.FromArgb(112, 128, 145);
        lblLoansCaption.Location = new Point(15, 19);
        lblLoansCaption.Name = "lblLoansCaption";
        lblLoansCaption.Size = new Size(107, 19);
        lblLoansCaption.TabIndex = 1;
        lblLoansCaption.Text = "BORCDA OLAN";
        // 
        // cardLate
        // 
        cardLate.BackColor = Color.White;
        cardLate.BorderStyle = BorderStyle.FixedSingle;
        cardLate.Controls.Add(lblOverdue);
        cardLate.Controls.Add(lblLateCaption);
        cardLate.Dock = DockStyle.Fill;
        cardLate.Location = new Point(852, 0);
        cardLate.Margin = new Padding(9, 0, 0, 0);
        cardLate.Name = "cardLate";
        cardLate.Padding = new Padding(16, 19, 16, 19);
        cardLate.Size = new Size(275, 189);
        cardLate.TabIndex = 3;
        // 
        // lblOverdue
        // 
        lblOverdue.AutoSize = true;
        lblOverdue.Font = new Font("Segoe UI Semibold", 24F);
        lblOverdue.ForeColor = Color.FromArgb(28, 43, 62);
        lblOverdue.Location = new Point(15, 57);
        lblOverdue.Name = "lblOverdue";
        lblOverdue.Size = new Size(45, 54);
        lblOverdue.TabIndex = 0;
        lblOverdue.Text = "0";
        // 
        // lblLateCaption
        // 
        lblLateCaption.AutoSize = true;
        lblLateCaption.Font = new Font("Segoe UI Semibold", 8F);
        lblLateCaption.ForeColor = Color.FromArgb(112, 128, 145);
        lblLateCaption.Location = new Point(15, 19);
        lblLateCaption.Name = "lblLateCaption";
        lblLateCaption.Size = new Size(124, 19);
        lblLateCaption.TabIndex = 1;
        lblLateCaption.Text = "MÜDDƏTİ KEÇƏN";
        // 
        // lowerGrid
        // 
        lowerGrid.ColumnCount = 2;
        lowerGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 61F));
        lowerGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 39F));
        lowerGrid.Controls.Add(activityPanel, 0, 0);
        lowerGrid.Controls.Add(quickPanel, 1, 0);
        lowerGrid.Dock = DockStyle.Fill;
        lowerGrid.Location = new Point(28, 225);
        lowerGrid.Margin = new Padding(3, 4, 3, 4);
        lowerGrid.Name = "lowerGrid";
        lowerGrid.RowCount = 1;
        lowerGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        lowerGrid.Size = new Size(1127, 651);
        lowerGrid.TabIndex = 1;
        // 
        // activityPanel
        // 
        activityPanel.BackColor = Color.White;
        activityPanel.BorderStyle = BorderStyle.FixedSingle;
        activityPanel.Controls.Add(dgvRecent);
        activityPanel.Controls.Add(lblRecentSubtitle);
        activityPanel.Controls.Add(lblRecentTitle);
        activityPanel.Dock = DockStyle.Fill;
        activityPanel.Location = new Point(0, 13);
        activityPanel.Margin = new Padding(0, 13, 9, 0);
        activityPanel.Name = "activityPanel";
        activityPanel.Padding = new Padding(16, 19, 16, 19);
        activityPanel.Size = new Size(678, 638);
        activityPanel.TabIndex = 0;
        // 
        // dgvRecent
        // 
        dgvRecent.ColumnHeadersHeight = 29;
        dgvRecent.Dock = DockStyle.Fill;
        dgvRecent.Location = new Point(16, 84);
        dgvRecent.Margin = new Padding(3, 4, 3, 4);
        dgvRecent.Name = "dgvRecent";
        dgvRecent.RowHeadersWidth = 51;
        dgvRecent.Size = new Size(644, 533);
        dgvRecent.TabIndex = 0;
        // 
        // lblRecentSubtitle
        // 
        lblRecentSubtitle.Dock = DockStyle.Top;
        lblRecentSubtitle.Font = new Font("Segoe UI", 9F);
        lblRecentSubtitle.ForeColor = Color.FromArgb(112, 128, 145);
        lblRecentSubtitle.Location = new Point(16, 52);
        lblRecentSubtitle.Name = "lblRecentSubtitle";
        lblRecentSubtitle.Size = new Size(644, 32);
        lblRecentSubtitle.TabIndex = 1;
        lblRecentSubtitle.Text = "Kitabxanadakı son hərəkətlər";
        // 
        // lblRecentTitle
        // 
        lblRecentTitle.Dock = DockStyle.Top;
        lblRecentTitle.Font = new Font("Segoe UI Semibold", 12F);
        lblRecentTitle.ForeColor = Color.FromArgb(28, 43, 62);
        lblRecentTitle.Location = new Point(16, 19);
        lblRecentTitle.Name = "lblRecentTitle";
        lblRecentTitle.Size = new Size(644, 33);
        lblRecentTitle.TabIndex = 2;
        lblRecentTitle.Text = "Son borc əməliyyatları";
        // 
        // quickPanel
        // 
        quickPanel.BackColor = Color.White;
        quickPanel.BorderStyle = BorderStyle.FixedSingle;
        quickPanel.Controls.Add(lblQuickTitle);
        quickPanel.Controls.Add(lblQuickSubtitle);
        quickPanel.Controls.Add(btnQuickBooks);
        quickPanel.Controls.Add(btnQuickReaders);
        quickPanel.Controls.Add(btnQuickLoans);
        quickPanel.Dock = DockStyle.Fill;
        quickPanel.Location = new Point(696, 13);
        quickPanel.Margin = new Padding(9, 13, 0, 0);
        quickPanel.Name = "quickPanel";
        quickPanel.Padding = new Padding(16, 19, 16, 19);
        quickPanel.Size = new Size(431, 638);
        quickPanel.TabIndex = 1;
        // 
        // lblQuickTitle
        // 
        lblQuickTitle.AutoSize = true;
        lblQuickTitle.Font = new Font("Segoe UI Semibold", 12F);
        lblQuickTitle.ForeColor = Color.FromArgb(28, 43, 62);
        lblQuickTitle.Location = new Point(34, 35);
        lblQuickTitle.Name = "lblQuickTitle";
        lblQuickTitle.Size = new Size(185, 28);
        lblQuickTitle.TabIndex = 0;
        lblQuickTitle.Text = "Sürətli əməliyyatlar";
        // 
        // lblQuickSubtitle
        // 
        lblQuickSubtitle.AutoSize = true;
        lblQuickSubtitle.Font = new Font("Segoe UI", 9F);
        lblQuickSubtitle.ForeColor = Color.FromArgb(112, 128, 145);
        lblQuickSubtitle.Location = new Point(34, 69);
        lblQuickSubtitle.Name = "lblQuickSubtitle";
        lblQuickSubtitle.Size = new Size(221, 20);
        lblQuickSubtitle.TabIndex = 1;
        lblQuickSubtitle.Text = "Ən çox istifadə olunan bölmələr";
        // 
        // btnQuickBooks
        // 
        btnQuickBooks.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        btnQuickBooks.Location = new Point(34, 121);
        btnQuickBooks.Margin = new Padding(3, 4, 3, 4);
        btnQuickBooks.Name = "btnQuickBooks";
        btnQuickBooks.Size = new Size(539, 87);
        btnQuickBooks.TabIndex = 2;
        btnQuickBooks.Text = "Kitab kataloqu\r\nKitab əlavə et və fondu idarə et";
        btnQuickBooks.TextAlign = ContentAlignment.MiddleLeft;
        btnQuickBooks.UseVisualStyleBackColor = false;
        btnQuickBooks.Click += btnQuickBooks_Click;
        // 
        // btnQuickReaders
        // 
        btnQuickReaders.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        btnQuickReaders.Location = new Point(34, 223);
        btnQuickReaders.Margin = new Padding(3, 4, 3, 4);
        btnQuickReaders.Name = "btnQuickReaders";
        btnQuickReaders.Size = new Size(539, 87);
        btnQuickReaders.TabIndex = 3;
        btnQuickReaders.Text = "Oxucu qeydiyyatı\r\nYeni oxucu məlumatlarını daxil et";
        btnQuickReaders.TextAlign = ContentAlignment.MiddleLeft;
        btnQuickReaders.UseVisualStyleBackColor = false;
        btnQuickReaders.Click += btnQuickReaders_Click;
        // 
        // btnQuickLoans
        // 
        btnQuickLoans.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        btnQuickLoans.Location = new Point(34, 324);
        btnQuickLoans.Margin = new Padding(3, 4, 3, 4);
        btnQuickLoans.Name = "btnQuickLoans";
        btnQuickLoans.Size = new Size(539, 87);
        btnQuickLoans.TabIndex = 4;
        btnQuickLoans.Text = "Kitab ver / qaytar\r\nBorc əməliyyatını qeyd et";
        btnQuickLoans.TextAlign = ContentAlignment.MiddleLeft;
        btnQuickLoans.UseVisualStyleBackColor = false;
        btnQuickLoans.Click += btnQuickLoans_Click;
        // 
        // headerPanel
        // 
        headerPanel.BackColor = Color.White;
        headerPanel.Controls.Add(lblPageTitle);
        headerPanel.Controls.Add(lblDate);
        headerPanel.Controls.Add(lblSystemBadge);
        headerPanel.Dock = DockStyle.Top;
        headerPanel.Location = new Point(0, 0);
        headerPanel.Margin = new Padding(3, 4, 3, 4);
        headerPanel.Name = "headerPanel";
        headerPanel.Size = new Size(1183, 117);
        headerPanel.TabIndex = 1;
        // 
        // lblPageTitle
        // 
        lblPageTitle.AutoSize = true;
        lblPageTitle.Font = new Font("Segoe UI Semibold", 20F);
        lblPageTitle.ForeColor = Color.FromArgb(28, 43, 62);
        lblPageTitle.Location = new Point(32, 19);
        lblPageTitle.Name = "lblPageTitle";
        lblPageTitle.Size = new Size(103, 46);
        lblPageTitle.TabIndex = 0;
        lblPageTitle.Text = "İcmal";
        // 
        // lblDate
        // 
        lblDate.AutoSize = true;
        lblDate.Font = new Font("Segoe UI", 9.5F);
        lblDate.ForeColor = Color.FromArgb(112, 128, 145);
        lblDate.Location = new Point(34, 71);
        lblDate.Name = "lblDate";
        lblDate.Size = new Size(41, 21);
        lblDate.TabIndex = 1;
        lblDate.Text = "Tarix";
        // 
        // lblSystemBadge
        // 
        lblSystemBadge.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblSystemBadge.BackColor = Color.FromArgb(225, 244, 240);
        lblSystemBadge.Font = new Font("Segoe UI Semibold", 9F);
        lblSystemBadge.ForeColor = Color.FromArgb(18, 133, 119);
        lblSystemBadge.Location = new Point(1917, 36);
        lblSystemBadge.Name = "lblSystemBadge";
        lblSystemBadge.Size = new Size(171, 43);
        lblSystemBadge.TabIndex = 2;
        lblSystemBadge.Text = "●  Sistem aktivdir";
        lblSystemBadge.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // statusStrip
        // 
        statusStrip.ImageScalingSize = new Size(20, 20);
        statusStrip.Items.AddRange(new ToolStripItem[] { statusLabel });
        statusStrip.Location = new Point(0, 1021);
        statusStrip.Name = "statusStrip";
        statusStrip.Padding = new Padding(1, 0, 16, 0);
        statusStrip.Size = new Size(1183, 26);
        statusStrip.SizingGrip = false;
        statusStrip.TabIndex = 2;
        // 
        // statusLabel
        // 
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(62, 20);
        statusLabel.Text = "Hazırdır";
        // 
        // DashboardForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 247, 250);
        ClientSize = new Size(1440, 1055);
        Controls.Add(rootLayout);
        Margin = new Padding(3, 4, 3, 4);
        MinimumSize = new Size(1232, 944);
        Name = "DashboardForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Kitabxana+ | İdarəetmə paneli";
        rootLayout.ResumeLayout(false);
        sidebarPanel.ResumeLayout(false);
        sidebarPanel.PerformLayout();
        contentPanel.ResumeLayout(false);
        contentPanel.PerformLayout();
        bodyLayout.ResumeLayout(false);
        statsGrid.ResumeLayout(false);
        cardBooks.ResumeLayout(false);
        cardBooks.PerformLayout();
        cardReaders.ResumeLayout(false);
        cardReaders.PerformLayout();
        cardLoans.ResumeLayout(false);
        cardLoans.PerformLayout();
        cardLate.ResumeLayout(false);
        cardLate.PerformLayout();
        lowerGrid.ResumeLayout(false);
        activityPanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvRecent).EndInit();
        quickPanel.ResumeLayout(false);
        quickPanel.PerformLayout();
        headerPanel.ResumeLayout(false);
        headerPanel.PerformLayout();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
    }

}
