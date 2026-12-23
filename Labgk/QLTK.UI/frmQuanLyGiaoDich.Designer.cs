namespace QLTK.UI
{
    partial class frmQuanLyGiaoDich
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            nmuChucNang = new ToolStripMenuItem();
            mnuGuiTien = new ToolStripMenuItem();
            mnuSoDu = new ToolStripMenuItem();
            mnuBaoCao = new ToolStripMenuItem();
            lblTieuDe = new Label();
            grpThongTinGiaoDich = new GroupBox();
            lblSTK = new Label();
            cboTaiKhoan = new ComboBox();
            lblGD = new Label();
            cboLoaiGiaoDich = new ComboBox();
            lblSoTien = new Label();
            txtSoTien = new TextBox();
            lblNoiDung = new Label();
            txtNoiDung = new TextBox();
            btnThem = new Button();
            dgvGiaoDich = new DataGridView();
            colID = new DataGridViewTextBoxColumn();
            colLoaiGD = new DataGridViewTextBoxColumn();
            colSoTien = new DataGridViewTextBoxColumn();
            colNoiDung = new DataGridViewTextBoxColumn();
            menuStrip1.SuspendLayout();
            grpThongTinGiaoDich.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGiaoDich).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { nmuChucNang });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(7, 2, 0, 2);
            menuStrip1.Size = new Size(1167, 24);
            menuStrip1.TabIndex = 0;
            // 
            // nmuChucNang
            // 
            nmuChucNang.DropDownItems.AddRange(new ToolStripItem[] { mnuGuiTien, mnuSoDu, mnuBaoCao });
            nmuChucNang.Name = "nmuChucNang";
            nmuChucNang.Size = new Size(77, 20);
            nmuChucNang.Text = "Chức năng";
            // 
            // mnuGuiTien
            // 
            mnuGuiTien.Name = "mnuGuiTien";
            mnuGuiTien.ShortcutKeys = Keys.F1;
            mnuGuiTien.Size = new Size(212, 22);
            mnuGuiTien.Text = "Các giao dịch Gửi Tiền";
            // 
            // mnuSoDu
            // 
            mnuSoDu.Name = "mnuSoDu";
            mnuSoDu.ShortcutKeys = Keys.F2;
            mnuSoDu.Size = new Size(212, 22);
            mnuSoDu.Text = "Số Dư Cuối Kỳ";
            // 
            // mnuBaoCao
            // 
            mnuBaoCao.Name = "mnuBaoCao";
            mnuBaoCao.ShortcutKeys = Keys.Control | Keys.R;
            mnuBaoCao.Size = new Size(212, 22);
            mnuBaoCao.Text = "Xuất Báo cáo";
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 18F);
            lblTieuDe.ForeColor = Color.Blue;
            lblTieuDe.Location = new Point(458, 70);
            lblTieuDe.Margin = new Padding(4, 0, 4, 0);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(223, 32);
            lblTieuDe.TabIndex = 3;
            lblTieuDe.Text = "Thông tin giao dịch";
            // 
            // grpThongTinGiaoDich
            // 
            grpThongTinGiaoDich.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            grpThongTinGiaoDich.Controls.Add(lblSTK);
            grpThongTinGiaoDich.Controls.Add(cboTaiKhoan);
            grpThongTinGiaoDich.Controls.Add(lblGD);
            grpThongTinGiaoDich.Controls.Add(cboLoaiGiaoDich);
            grpThongTinGiaoDich.Controls.Add(lblSoTien);
            grpThongTinGiaoDich.Controls.Add(txtSoTien);
            grpThongTinGiaoDich.Controls.Add(lblNoiDung);
            grpThongTinGiaoDich.Controls.Add(txtNoiDung);
            grpThongTinGiaoDich.Controls.Add(btnThem);
            grpThongTinGiaoDich.Location = new Point(23, 129);
            grpThongTinGiaoDich.Margin = new Padding(4, 3, 4, 3);
            grpThongTinGiaoDich.Name = "grpThongTinGiaoDich";
            grpThongTinGiaoDich.Padding = new Padding(4, 3, 4, 3);
            grpThongTinGiaoDich.Size = new Size(350, 554);
            grpThongTinGiaoDich.TabIndex = 1;
            grpThongTinGiaoDich.TabStop = false;
            grpThongTinGiaoDich.Text = "Thông tin giao dịch";
            // 
            // lblSTK
            // 
            lblSTK.AutoSize = true;
            lblSTK.Location = new Point(21, 44);
            lblSTK.Margin = new Padding(4, 0, 4, 0);
            lblSTK.Name = "lblSTK";
            lblSTK.Size = new Size(37, 15);
            lblSTK.TabIndex = 0;
            lblSTK.Text = "Số TK";
            // 
            // cboTaiKhoan
            // 
            cboTaiKhoan.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTaiKhoan.FormattingEnabled = true;
            cboTaiKhoan.Location = new Point(21, 67);
            cboTaiKhoan.Margin = new Padding(4, 3, 4, 3);
            cboTaiKhoan.Name = "cboTaiKhoan";
            cboTaiKhoan.Size = new Size(305, 23);
            cboTaiKhoan.TabIndex = 0;
            // 
            // lblGD
            // 
            lblGD.AutoSize = true;
            lblGD.Location = new Point(21, 130);
            lblGD.Margin = new Padding(4, 0, 4, 0);
            lblGD.Name = "lblGD";
            lblGD.Size = new Size(23, 15);
            lblGD.TabIndex = 1;
            lblGD.Text = "GD";
            // 
            // cboLoaiGiaoDich
            // 
            cboLoaiGiaoDich.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiGiaoDich.FormattingEnabled = true;
            cboLoaiGiaoDich.Items.AddRange(new object[] { "Nhận tiền", "Rút tiền" });
            cboLoaiGiaoDich.Location = new Point(21, 153);
            cboLoaiGiaoDich.Margin = new Padding(4, 3, 4, 3);
            cboLoaiGiaoDich.Name = "cboLoaiGiaoDich";
            cboLoaiGiaoDich.Size = new Size(305, 23);
            cboLoaiGiaoDich.TabIndex = 1;
            // 
            // lblSoTien
            // 
            lblSoTien.AutoSize = true;
            lblSoTien.Location = new Point(21, 217);
            lblSoTien.Margin = new Padding(4, 0, 4, 0);
            lblSoTien.Name = "lblSoTien";
            lblSoTien.Size = new Size(46, 15);
            lblSoTien.TabIndex = 2;
            lblSoTien.Text = "Số Tiền";
            // 
            // txtSoTien
            // 
            txtSoTien.Location = new Point(21, 240);
            txtSoTien.Margin = new Padding(4, 3, 4, 3);
            txtSoTien.Name = "txtSoTien";
            txtSoTien.Size = new Size(305, 23);
            txtSoTien.TabIndex = 2;
            // 
            // lblNoiDung
            // 
            lblNoiDung.AutoSize = true;
            lblNoiDung.Location = new Point(21, 303);
            lblNoiDung.Margin = new Padding(4, 0, 4, 0);
            lblNoiDung.Name = "lblNoiDung";
            lblNoiDung.Size = new Size(57, 15);
            lblNoiDung.TabIndex = 3;
            lblNoiDung.Text = "Nội dung";
            // 
            // txtNoiDung
            // 
            txtNoiDung.Location = new Point(21, 327);
            txtNoiDung.Margin = new Padding(4, 3, 4, 3);
            txtNoiDung.Multiline = true;
            txtNoiDung.Name = "txtNoiDung";
            txtNoiDung.Size = new Size(305, 132);
            txtNoiDung.TabIndex = 3;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(21, 490);
            btnThem.Margin = new Padding(4, 3, 4, 3);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(306, 42);
            btnThem.TabIndex = 4;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            // 
            // dgvGiaoDich
            // 
            dgvGiaoDich.AllowUserToAddRows = false;
            dgvGiaoDich.AllowUserToDeleteRows = false;
            dgvGiaoDich.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvGiaoDich.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGiaoDich.BackgroundColor = Color.FromArgb(224, 224, 224);
            dgvGiaoDich.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGiaoDich.Columns.AddRange(new DataGridViewColumn[] { colID, colLoaiGD, colSoTien, colNoiDung });
            dgvGiaoDich.Location = new Point(397, 129);
            dgvGiaoDich.Margin = new Padding(4, 3, 4, 3);
            dgvGiaoDich.Name = "dgvGiaoDich";
            dgvGiaoDich.ReadOnly = true;
            dgvGiaoDich.MultiSelect = false;
            dgvGiaoDich.RowHeadersWidth = 18;
            dgvGiaoDich.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGiaoDich.Size = new Size(747, 554);
            dgvGiaoDich.TabIndex = 2;
            dgvGiaoDich.CellClick += dgvGiaoDich_CellClick;
            // 
            // colID
            // 
            colID.DataPropertyName = "Id";
            colID.HeaderText = "ID";
            colID.Name = "colID";
            colID.ReadOnly = true;
            // 
            // colLoaiGD
            // 
            colLoaiGD.DataPropertyName = "LoaiGD";
            colLoaiGD.HeaderText = "Loại GD";
            colLoaiGD.Name = "colLoaiGD";
            colLoaiGD.ReadOnly = true;
            // 
            // colSoTien
            // 
            colSoTien.DataPropertyName = "SoTien";
            colSoTien.HeaderText = "Số Tiền";
            colSoTien.Name = "colSoTien";
            colSoTien.ReadOnly = true;
            // 
            // colNoiDung
            // 
            colNoiDung.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colNoiDung.DataPropertyName = "NoiDung";
            colNoiDung.HeaderText = "Nội Dung";
            colNoiDung.Name = "colNoiDung";
            colNoiDung.ReadOnly = true;
            // 
            // frmQuanLyGiaoDich
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 240, 240);
            ClientSize = new Size(1167, 715);
            Controls.Add(dgvGiaoDich);
            Controls.Add(grpThongTinGiaoDich);
            Controls.Add(lblTieuDe);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Margin = new Padding(4, 3, 4, 3);
            Name = "frmQuanLyGiaoDich";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý giao dịch";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            grpThongTinGiaoDich.ResumeLayout(false);
            grpThongTinGiaoDich.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGiaoDich).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem nmuChucNang;
        private ToolStripMenuItem mnuGuiTien;
        private ToolStripMenuItem mnuSoDu;
        private ToolStripMenuItem mnuBaoCao;
        private Label lblTieuDe;
        private GroupBox grpThongTinGiaoDich;
        private Label lblSTK;
        private ComboBox cboTaiKhoan;
        private Label lblGD;
        private ComboBox cboLoaiGiaoDich;
        private Label lblSoTien;
        private TextBox txtSoTien;
        private Label lblNoiDung;
        private TextBox txtNoiDung;
        private Button btnThem;
        private DataGridView dgvGiaoDich;
        private DataGridViewTextBoxColumn colID;
        private DataGridViewTextBoxColumn colLoaiGD;
        private DataGridViewTextBoxColumn colSoTien;
        private DataGridViewTextBoxColumn colNoiDung;
    }
}
