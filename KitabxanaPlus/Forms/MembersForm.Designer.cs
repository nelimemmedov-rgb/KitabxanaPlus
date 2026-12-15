#nullable enable
namespace KitabxanaPlus.Forms;

partial class MembersForm
{
    private System.ComponentModel.IContainer? components = null;
    private Panel headerPanel = null!; private Label lblPageTitle = null!; private Label lblPageSubtitle = null!;
    private Panel editorPanel = null!; private Label lblName = null!; private Label lblPhone = null!; private Label lblEmail = null!;
    private TextBox txtName = null!; private TextBox txtPhone = null!; private TextBox txtEmail = null!;
    private Button btnAdd = null!; private Button btnUpdate = null!; private Button btnDelete = null!; private Button btnClear = null!;
    private Panel listPanel = null!; private Label lblReaders = null!; private TextBox txtSearch = null!; private Label lblSearchHint = null!; private DataGridView dgvReaders = null!;
    private StatusStrip statusStrip = null!; private ToolStripStatusLabel statusLabel = null!;

    protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

    private void InitializeComponent()
    {
        headerPanel = new Panel();
        lblPageTitle = new Label();
        lblPageSubtitle = new Label();
        editorPanel = new Panel();
        lblName = new Label();
        lblPhone = new Label();
        lblEmail = new Label();
        txtName = new TextBox();
        txtPhone = new TextBox();
        txtEmail = new TextBox();
        btnAdd = new Button();
        btnUpdate = new Button();
        btnDelete = new Button();
        btnClear = new Button();
        listPanel = new Panel();
        dgvReaders = new DataGridView();
        lblSearchHint = new Label();
        txtSearch = new TextBox();
        lblReaders = new Label();
        statusStrip = new StatusStrip();
        statusLabel = new ToolStripStatusLabel();
        headerPanel.SuspendLayout();
        editorPanel.SuspendLayout();
        listPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvReaders).BeginInit();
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
        lblPageTitle.Size = new Size(150, 45);
        lblPageTitle.TabIndex = 0;
        lblPageTitle.Text = "Oxucular";
        // 
        // lblPageSubtitle
        // 
        lblPageSubtitle.AutoSize = true;
        lblPageSubtitle.Font = new Font("Segoe UI", 9.5F);
        lblPageSubtitle.ForeColor = Color.FromArgb(112, 128, 145);
        lblPageSubtitle.Location = new Point(34, 71);
        lblPageSubtitle.Name = "lblPageSubtitle";
        lblPageSubtitle.Size = new Size(418, 21);
        lblPageSubtitle.TabIndex = 1;
        lblPageSubtitle.Text = "Oxucu bazasını idarə edin və əlaqə məlumatlarını yeniləyin.";
        // 
        // editorPanel
        // 
        editorPanel.BackColor = Color.White;
        editorPanel.BorderStyle = BorderStyle.FixedSingle;
        editorPanel.Controls.Add(lblName);
        editorPanel.Controls.Add(lblPhone);
        editorPanel.Controls.Add(lblEmail);
        editorPanel.Controls.Add(txtName);
        editorPanel.Controls.Add(txtPhone);
        editorPanel.Controls.Add(txtEmail);
        editorPanel.Controls.Add(btnAdd);
        editorPanel.Controls.Add(btnUpdate);
        editorPanel.Controls.Add(btnDelete);
        editorPanel.Controls.Add(btnClear);
        editorPanel.Dock = DockStyle.Top;
        editorPanel.Location = new Point(0, 117);
        editorPanel.Margin = new Padding(3, 4, 3, 4);
        editorPanel.Name = "editorPanel";
        editorPanel.Padding = new Padding(16, 19, 16, 19);
        editorPanel.Size = new Size(1280, 210);
        editorPanel.TabIndex = 1;
        // 
        // lblName
        // 
        lblName.AutoSize = true;
        lblName.Font = new Font("Segoe UI Semibold", 9F);
        lblName.ForeColor = Color.FromArgb(112, 128, 145);
        lblName.Location = new Point(37, 32);
        lblName.Name = "lblName";
        lblName.Size = new Size(92, 20);
        lblName.TabIndex = 0;
        lblName.Text = "Ad və soyad";
        // 
        // lblPhone
        // 
        lblPhone.AutoSize = true;
        lblPhone.Font = new Font("Segoe UI Semibold", 9F);
        lblPhone.ForeColor = Color.FromArgb(112, 128, 145);
        lblPhone.Location = new Point(377, 32);
        lblPhone.Name = "lblPhone";
        lblPhone.Size = new Size(59, 20);
        lblPhone.TabIndex = 1;
        lblPhone.Text = "Telefon";
        // 
        // lblEmail
        // 
        lblEmail.AutoSize = true;
        lblEmail.Font = new Font("Segoe UI Semibold", 9F);
        lblEmail.ForeColor = Color.FromArgb(112, 128, 145);
        lblEmail.Location = new Point(647, 32);
        lblEmail.Name = "lblEmail";
        lblEmail.Size = new Size(53, 20);
        lblEmail.TabIndex = 2;
        lblEmail.Text = "E-poçt";
        // 
        // txtName
        // 
        txtName.Font = new Font("Segoe UI", 10F);
        txtName.Location = new Point(21, 45);
        txtName.Margin = new Padding(3, 4, 3, 4);
        txtName.MaxLength = 100;
        txtName.Name = "txtName";
        txtName.PlaceholderText = "Oxucunun tam adı";
        txtName.Size = new Size(319, 30);
        txtName.TabIndex = 3;
        // 
        // txtPhone
        // 
        txtPhone.Font = new Font("Segoe UI", 10F);
        txtPhone.Location = new Point(361, 45);
        txtPhone.Margin = new Padding(3, 4, 3, 4);
        txtPhone.MaxLength = 40;
        txtPhone.Name = "txtPhone";
        txtPhone.PlaceholderText = "+994 ...";
        txtPhone.Size = new Size(251, 30);
        txtPhone.TabIndex = 4;
        // 
        // txtEmail
        // 
        txtEmail.Font = new Font("Segoe UI", 10F);
        txtEmail.Location = new Point(631, 45);
        txtEmail.Margin = new Padding(3, 4, 3, 4);
        txtEmail.MaxLength = 120;
        txtEmail.Name = "txtEmail";
        txtEmail.PlaceholderText = "e-poçt ünvanı (istəyə görə)";
        txtEmail.Size = new Size(319, 30);
        txtEmail.TabIndex = 5;
        // 
        // btnAdd
        // 
        btnAdd.Location = new Point(21, 121);
        btnAdd.Margin = new Padding(3, 4, 3, 4);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(175, 48);
        btnAdd.TabIndex = 6;
        btnAdd.Text = "＋  Qeydiyyata al";
        btnAdd.UseVisualStyleBackColor = false;
        btnAdd.Click += btnAdd_Click;
        // 
        // btnUpdate
        // 
        btnUpdate.Location = new Point(207, 121);
        btnUpdate.Margin = new Padding(3, 4, 3, 4);
        btnUpdate.Name = "btnUpdate";
        btnUpdate.Size = new Size(166, 48);
        btnUpdate.TabIndex = 7;
        btnUpdate.Text = "Məlumatı dəyiş";
        btnUpdate.UseVisualStyleBackColor = false;
        btnUpdate.Click += btnUpdate_Click;
        // 
        // btnDelete
        // 
        btnDelete.Location = new Point(384, 121);
        btnDelete.Margin = new Padding(3, 4, 3, 4);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(91, 48);
        btnDelete.TabIndex = 8;
        btnDelete.Text = "Sil";
        btnDelete.UseVisualStyleBackColor = false;
        btnDelete.Click += btnDelete_Click;
        // 
        // btnClear
        // 
        btnClear.Location = new Point(487, 121);
        btnClear.Margin = new Padding(3, 4, 3, 4);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(109, 48);
        btnClear.TabIndex = 9;
        btnClear.Text = "Təmizlə";
        btnClear.UseVisualStyleBackColor = false;
        btnClear.Click += btnClear_Click;
        // 
        // listPanel
        // 
        listPanel.BackColor = Color.White;
        listPanel.BorderStyle = BorderStyle.FixedSingle;
        listPanel.Controls.Add(dgvReaders);
        listPanel.Controls.Add(lblSearchHint);
        listPanel.Controls.Add(txtSearch);
        listPanel.Controls.Add(lblReaders);
        listPanel.Dock = DockStyle.Fill;
        listPanel.Location = new Point(0, 327);
        listPanel.Margin = new Padding(3, 4, 3, 4);
        listPanel.Name = "listPanel";
        listPanel.Padding = new Padding(16, 19, 16, 19);
        listPanel.Size = new Size(1280, 660);
        listPanel.TabIndex = 0;
        // 
        // dgvReaders
        // 
        dgvReaders.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvReaders.ColumnHeadersHeight = 29;
        dgvReaders.Location = new Point(19, 128);
        dgvReaders.Margin = new Padding(3, 4, 3, 4);
        dgvReaders.Name = "dgvReaders";
        dgvReaders.RowHeadersWidth = 51;
        dgvReaders.Size = new Size(2203, 983);
        dgvReaders.TabIndex = 0;
        dgvReaders.CellClick += dgvReaders_CellClick;
        // 
        // lblSearchHint
        // 
        lblSearchHint.AutoSize = true;
        lblSearchHint.Font = new Font("Segoe UI", 9F);
        lblSearchHint.ForeColor = Color.FromArgb(112, 128, 145);
        lblSearchHint.Location = new Point(429, 93);
        lblSearchHint.Name = "lblSearchHint";
        lblSearchHint.Size = new Size(237, 20);
        lblSearchHint.TabIndex = 1;
        lblSearchHint.Text = "Oxucu seçərək məlumatları dəyişin";
        // 
        // txtSearch
        // 
        txtSearch.Font = new Font("Segoe UI", 10F);
        txtSearch.Location = new Point(21, 56);
        txtSearch.Margin = new Padding(3, 4, 3, 4);
        txtSearch.Name = "txtSearch";
        txtSearch.PlaceholderText = "Ad, telefon və ya e-poçt...";
        txtSearch.Size = new Size(377, 30);
        txtSearch.TabIndex = 2;
        txtSearch.TextChanged += txtSearch_TextChanged;
        // 
        // lblReaders
        // 
        lblReaders.AutoSize = true;
        lblReaders.Font = new Font("Segoe UI Semibold", 12F);
        lblReaders.ForeColor = Color.FromArgb(28, 43, 62);
        lblReaders.Location = new Point(19, 19);
        lblReaders.Name = "lblReaders";
        lblReaders.Size = new Size(141, 28);
        lblReaders.TabIndex = 3;
        lblReaders.Text = "Oxucu siyahısı";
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
        statusLabel.Size = new Size(101, 20);
        statusLabel.Text = "Oxucu siyahısı";
        // 
        // MembersForm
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
        Name = "MembersForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Oxucular | Kitabxana+";
        headerPanel.ResumeLayout(false);
        headerPanel.PerformLayout();
        editorPanel.ResumeLayout(false);
        editorPanel.PerformLayout();
        listPanel.ResumeLayout(false);
        listPanel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvReaders).EndInit();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
