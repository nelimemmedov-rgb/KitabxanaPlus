#nullable enable
namespace KitabxanaPlus.Forms;

partial class ReportsForm
{
    private System.ComponentModel.IContainer? components = null;
    private Panel headerPanel = null!; private Label lblPageTitle = null!; private Label lblPageSubtitle = null!;
    private TableLayoutPanel reportsLayout = null!; private TableLayoutPanel statsLayout = null!; private TableLayoutPanel tablesLayout = null!;
    private Panel cardBooks = null!; private Panel cardReaders = null!; private Panel cardActive = null!; private Panel cardLate = null!;
    private Label lblBooksCaption = null!; private Label lblReadersCaption = null!; private Label lblActiveCaption = null!; private Label lblLateCaption = null!;
    private Label lblBookCount = null!; private Label lblReaderCount = null!; private Label lblActiveCount = null!; private Label lblLateCount = null!;
    private Panel popularPanel = null!; private Panel overduePanel = null!; private Label lblPopular = null!; private Label lblPopularHint = null!; private Label lblOverdue = null!; private Label lblOverdueHint = null!;
    private DataGridView dgvPopular = null!; private DataGridView dgvOverdue = null!; private Panel footerPanel = null!; private Button btnExport = null!; private Label lblExportHint = null!;
    private StatusStrip statusStrip = null!; private ToolStripStatusLabel statusLabel = null!;

    protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container(); headerPanel = new Panel(); lblPageTitle = new Label(); lblPageSubtitle = new Label();
        reportsLayout = new TableLayoutPanel(); statsLayout = new TableLayoutPanel(); tablesLayout = new TableLayoutPanel();
        cardBooks = new Panel(); cardReaders = new Panel(); cardActive = new Panel(); cardLate = new Panel();
        lblBooksCaption = new Label(); lblReadersCaption = new Label(); lblActiveCaption = new Label(); lblLateCaption = new Label();
        lblBookCount = new Label(); lblReaderCount = new Label(); lblActiveCount = new Label(); lblLateCount = new Label();
        popularPanel = new Panel(); overduePanel = new Panel(); lblPopular = new Label(); lblPopularHint = new Label(); lblOverdue = new Label(); lblOverdueHint = new Label();
        dgvPopular = new DataGridView(); dgvOverdue = new DataGridView(); footerPanel = new Panel(); btnExport = new Button(); lblExportHint = new Label(); statusStrip = new StatusStrip(); statusLabel = new ToolStripStatusLabel();
        ((System.ComponentModel.ISupportInitialize)dgvPopular).BeginInit(); ((System.ComponentModel.ISupportInitialize)dgvOverdue).BeginInit(); SuspendLayout();

        headerPanel.BackColor = Color.White; headerPanel.Controls.Add(lblPageTitle); headerPanel.Controls.Add(lblPageSubtitle); headerPanel.Dock = DockStyle.Top; headerPanel.Height = 88; headerPanel.Name = "headerPanel";
        lblPageTitle.AutoSize = true; lblPageTitle.Font = new Font("Segoe UI Semibold", 19F); lblPageTitle.ForeColor = Color.FromArgb(28, 43, 62); lblPageTitle.Location = new Point(28, 12); lblPageTitle.Name = "lblPageTitle"; lblPageTitle.Text = "Hesabatlar";
        lblPageSubtitle.AutoSize = true; lblPageSubtitle.Font = new Font("Segoe UI", 9.5F); lblPageSubtitle.ForeColor = Color.FromArgb(112, 128, 145); lblPageSubtitle.Location = new Point(30, 53); lblPageSubtitle.Name = "lblPageSubtitle"; lblPageSubtitle.Text = "Kitab fondu, oxucu fəaliyyəti və gecikmiş borclar üzrə icmal.";

        reportsLayout.ColumnCount = 1; reportsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F)); reportsLayout.RowCount = 3;
        reportsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 142F)); reportsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F)); reportsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
        reportsLayout.Dock = DockStyle.Fill; reportsLayout.Padding = new Padding(20, 16, 20, 10); reportsLayout.Name = "reportsLayout";

        statsLayout.ColumnCount = 4; statsLayout.RowCount = 1; statsLayout.Dock = DockStyle.Fill; statsLayout.Name = "statsLayout";
        statsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F)); statsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        statsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F)); statsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        statsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        cardBooks.BackColor = Color.White; cardBooks.BorderStyle = BorderStyle.FixedSingle; cardBooks.Dock = DockStyle.Fill; cardBooks.Margin = new Padding(0, 0, 12, 0); cardBooks.Padding = new Padding(15);
        lblBooksCaption.AutoSize = true; lblBooksCaption.Font = new Font("Segoe UI Semibold", 8.5F); lblBooksCaption.ForeColor = Color.FromArgb(112, 128, 145); lblBooksCaption.Location = new Point(14, 15); lblBooksCaption.Text = "KİTAB NÜSXƏLƏRİ";
        lblBookCount.AutoSize = true; lblBookCount.Font = new Font("Segoe UI Semibold", 23F); lblBookCount.ForeColor = Color.FromArgb(28, 43, 62); lblBookCount.Location = new Point(14, 46); lblBookCount.Text = "0";
        cardBooks.Controls.Add(lblBookCount); cardBooks.Controls.Add(lblBooksCaption);
        cardReaders.BackColor = Color.White; cardReaders.BorderStyle = BorderStyle.FixedSingle; cardReaders.Dock = DockStyle.Fill; cardReaders.Margin = new Padding(0, 0, 12, 0); cardReaders.Padding = new Padding(15);
        lblReadersCaption.AutoSize = true; lblReadersCaption.Font = new Font("Segoe UI Semibold", 8.5F); lblReadersCaption.ForeColor = Color.FromArgb(112, 128, 145); lblReadersCaption.Location = new Point(14, 15); lblReadersCaption.Text = "OXUCULAR";
        lblReaderCount.AutoSize = true; lblReaderCount.Font = new Font("Segoe UI Semibold", 23F); lblReaderCount.ForeColor = Color.FromArgb(28, 43, 62); lblReaderCount.Location = new Point(14, 46); lblReaderCount.Text = "0";
        cardReaders.Controls.Add(lblReaderCount); cardReaders.Controls.Add(lblReadersCaption);
        cardActive.BackColor = Color.White; cardActive.BorderStyle = BorderStyle.FixedSingle; cardActive.Dock = DockStyle.Fill; cardActive.Margin = new Padding(0, 0, 12, 0); cardActive.Padding = new Padding(15);
        lblActiveCaption.AutoSize = true; lblActiveCaption.Font = new Font("Segoe UI Semibold", 8.5F); lblActiveCaption.ForeColor = Color.FromArgb(112, 128, 145); lblActiveCaption.Location = new Point(14, 15); lblActiveCaption.Text = "AKTİV BORCLAR";
        lblActiveCount.AutoSize = true; lblActiveCount.Font = new Font("Segoe UI Semibold", 23F); lblActiveCount.ForeColor = Color.FromArgb(28, 43, 62); lblActiveCount.Location = new Point(14, 46); lblActiveCount.Text = "0";
        cardActive.Controls.Add(lblActiveCount); cardActive.Controls.Add(lblActiveCaption);
        cardLate.BackColor = Color.White; cardLate.BorderStyle = BorderStyle.FixedSingle; cardLate.Dock = DockStyle.Fill; cardLate.Margin = new Padding(0); cardLate.Padding = new Padding(15);
        lblLateCaption.AutoSize = true; lblLateCaption.Font = new Font("Segoe UI Semibold", 8.5F); lblLateCaption.ForeColor = Color.FromArgb(112, 128, 145); lblLateCaption.Location = new Point(14, 15); lblLateCaption.Text = "GECİKMİŞ";
        lblLateCount.AutoSize = true; lblLateCount.Font = new Font("Segoe UI Semibold", 23F); lblLateCount.ForeColor = Color.FromArgb(28, 43, 62); lblLateCount.Location = new Point(14, 46); lblLateCount.Text = "0";
        cardLate.Controls.Add(lblLateCount); cardLate.Controls.Add(lblLateCaption);
        statsLayout.Controls.Add(cardBooks, 0, 0); statsLayout.Controls.Add(cardReaders, 1, 0); statsLayout.Controls.Add(cardActive, 2, 0); statsLayout.Controls.Add(cardLate, 3, 0);

        tablesLayout.ColumnCount = 2; tablesLayout.RowCount = 1; tablesLayout.Dock = DockStyle.Fill; tablesLayout.Name = "tablesLayout";
        tablesLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F)); tablesLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F)); tablesLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        popularPanel.BackColor = Color.White; popularPanel.BorderStyle = BorderStyle.FixedSingle; popularPanel.Controls.Add(dgvPopular); popularPanel.Controls.Add(lblPopularHint); popularPanel.Controls.Add(lblPopular); popularPanel.Dock = DockStyle.Fill; popularPanel.Margin = new Padding(0, 0, 8, 0); popularPanel.Padding = new Padding(14); popularPanel.Name = "popularPanel";
        lblPopular.AutoSize = true; lblPopular.Font = new Font("Segoe UI Semibold", 12F); lblPopular.ForeColor = Color.FromArgb(28, 43, 62); lblPopular.Location = new Point(16, 12); lblPopular.Text = "Ən çox verilən kitablar";
        lblPopularHint.AutoSize = true; lblPopularHint.Font = new Font("Segoe UI", 9F); lblPopularHint.ForeColor = Color.FromArgb(112, 128, 145); lblPopularHint.Location = new Point(16, 39); lblPopularHint.Text = "Ümumi borc sayına görə";
        dgvPopular.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right; dgvPopular.Location = new Point(16, 68); dgvPopular.Name = "dgvPopular"; dgvPopular.Size = new Size(480, 340);
        overduePanel.BackColor = Color.White; overduePanel.BorderStyle = BorderStyle.FixedSingle; overduePanel.Controls.Add(dgvOverdue); overduePanel.Controls.Add(lblOverdueHint); overduePanel.Controls.Add(lblOverdue); overduePanel.Dock = DockStyle.Fill; overduePanel.Margin = new Padding(8, 0, 0, 0); overduePanel.Padding = new Padding(14); overduePanel.Name = "overduePanel";
        lblOverdue.AutoSize = true; lblOverdue.Font = new Font("Segoe UI Semibold", 12F); lblOverdue.ForeColor = Color.FromArgb(28, 43, 62); lblOverdue.Location = new Point(16, 12); lblOverdue.Text = "Gecikmiş qaytarılmalar";
        lblOverdueHint.AutoSize = true; lblOverdueHint.Font = new Font("Segoe UI", 9F); lblOverdueHint.ForeColor = Color.FromArgb(112, 128, 145); lblOverdueHint.Location = new Point(16, 39); lblOverdueHint.Text = "Qaytarılma müddəti keçmiş kitablar";
        dgvOverdue.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right; dgvOverdue.Location = new Point(16, 68); dgvOverdue.Name = "dgvOverdue"; dgvOverdue.Size = new Size(480, 340);
        tablesLayout.Controls.Add(popularPanel, 0, 0); tablesLayout.Controls.Add(overduePanel, 1, 0);

        footerPanel.Dock = DockStyle.Fill; footerPanel.Name = "footerPanel";
        btnExport.Anchor = AnchorStyles.Left | AnchorStyles.Bottom; btnExport.Location = new Point(0, 8); btnExport.Name = "btnExport"; btnExport.Size = new Size(225, 38); btnExport.Text = "⇩  CSV hesabatını ixrac et"; btnExport.UseVisualStyleBackColor = false; btnExport.Click += btnExport_Click;
        lblExportHint.AutoSize = true; lblExportHint.Font = new Font("Segoe UI", 9F); lblExportHint.ForeColor = Color.FromArgb(112, 128, 145); lblExportHint.Location = new Point(244, 19); lblExportHint.Text = "CSV faylı Excel-də açıla bilər.";
        footerPanel.Controls.Add(btnExport); footerPanel.Controls.Add(lblExportHint);

        reportsLayout.Controls.Add(statsLayout, 0, 0); reportsLayout.Controls.Add(tablesLayout, 0, 1); reportsLayout.Controls.Add(footerPanel, 0, 2);
        statusStrip.Dock = DockStyle.Bottom; statusStrip.Items.AddRange(new ToolStripItem[] { statusLabel }); statusStrip.Name = "statusStrip"; statusStrip.SizingGrip = false; statusLabel.Name = "statusLabel"; statusLabel.Text = "Hesabatlar";
        AutoScaleDimensions = new SizeF(7F, 15F); AutoScaleMode = AutoScaleMode.Font; BackColor = Color.FromArgb(244, 247, 250);
        ClientSize = new Size(1200, 800); Controls.Add(reportsLayout); Controls.Add(headerPanel); Controls.Add(statusStrip); MinimumSize = new Size(1080, 700); Name = "ReportsForm"; StartPosition = FormStartPosition.CenterParent; Text = "Hesabatlar | Kitabxana+";
        ((System.ComponentModel.ISupportInitialize)dgvPopular).EndInit(); ((System.ComponentModel.ISupportInitialize)dgvOverdue).EndInit(); ResumeLayout(false); PerformLayout();
    }

}
