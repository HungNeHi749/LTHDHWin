using BLL;
using DAL.Models;

namespace UI
{
    public class FrmSinhVien : Form
    {
        private readonly SinhVienService sinhVienService = new();

        // Khai báo các Control
        private MenuStrip menuStrip;
        private ToolStripMenuItem menuTep;
        private ToolStripMenuItem menuDuLieu;

        private Panel pnlHeader;
        private Label lblTieuDe;

        private SplitContainer splitContainer;
        private GroupBox grpThongTin;

        private Label lblMaSV;
        private Label lblHoTen;
        private Label lblNgaySinh;
        private Label lblGioiTinh;
        private Label lblDiemTB;

        private TextBox txtMaSV;
        private TextBox txtHoTen;
        private TextBox txtDiemTB;

        private DateTimePicker dtpNgaySinh;

        private RadioButton rdoNam;
        private RadioButton rdoNu;

        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;

        private DataGridView dgvSinhVien;

        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblTrangThai;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private ToolStripStatusLabel lblTongSoSinhVien;

        public FrmSinhVien()
        {
            InitializeComponent();

            btnThem!.Click += async (_, _) => await ThemSinhVienAsync();
            btnSua!.Click += async (_, _) => await CapNhatSinhVienAsync();
            btnXoa!.Click += async (_, _) => await XoaSinhVienAsync();
            btnLamMoi!.Click += async (_, _) => await LamMoiAsync();
            dgvSinhVien!.SelectionChanged += (_, _) => HienThiSinhVienDuocChon();

            var container = splitContainer!;
            Shown += async (_, _) =>
            {
                container.SplitterDistance = Math.Min(
                    290,
                    container.Width - container.Panel2MinSize - container.SplitterWidth);
                await TaiDanhSachSinhVienAsync();
            };
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            menuStrip = new MenuStrip();
            menuTep = new ToolStripMenuItem();
            menuDuLieu = new ToolStripMenuItem();
            pnlHeader = new Panel();
            lblTieuDe = new Label();
            splitContainer = new SplitContainer();
            grpThongTin = new GroupBox();
            txtMaSV = new TextBox();
            txtHoTen = new TextBox();
            dtpNgaySinh = new DateTimePicker();
            rdoNam = new RadioButton();
            rdoNu = new RadioButton();
            txtDiemTB = new TextBox();
            lblMaSV = TaoLabel("Mã sinh viên:", 15, 30);
            lblHoTen = TaoLabel("Họ tên:", 15, 95);
            lblNgaySinh = TaoLabel("Ngày sinh:", 15, 160);
            lblGioiTinh = TaoLabel("Giới tính:", 15, 225);
            lblDiemTB = TaoLabel("Điểm trung bình:", 15, 340);
            btnThem = TaoButton("Thêm", Color.FromArgb(25, 145, 95), 15, 420);
            btnSua = TaoButton("Cập nhật", Color.FromArgb(15, 105, 230), 140, 420);
            btnXoa = TaoButton("Xóa", Color.FromArgb(220, 55, 70), 15, 465);
            btnLamMoi = TaoButton("Làm mới", Color.FromArgb(105, 115, 125), 140, 465);
            dgvSinhVien = new DataGridView();
            statusStrip = new StatusStrip();
            lblTrangThai = new ToolStripStatusLabel();
            lblTongSoSinhVien = new ToolStripStatusLabel();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
            menuStrip.SuspendLayout();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer).BeginInit();
            splitContainer.Panel1.SuspendLayout();
            splitContainer.Panel2.SuspendLayout();
            splitContainer.SuspendLayout();
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).BeginInit();
            statusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip
            // 
            menuStrip.Items.AddRange(new ToolStripItem[] { menuTep, menuDuLieu });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new Size(984, 24);
            menuStrip.TabIndex = 3;
            // 
            // menuTep
            // 
            menuTep.Name = "menuTep";
            menuTep.Size = new Size(39, 20);
            menuTep.Text = "Tệp";
            // 
            // menuDuLieu
            // 
            menuDuLieu.Name = "menuDuLieu";
            menuDuLieu.Size = new Size(56, 20);
            menuDuLieu.Text = "Dữ liệu";
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(232, 241, 255);
            pnlHeader.Controls.Add(lblTieuDe);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 24);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(984, 75);
            pnlHeader.TabIndex = 1;
            // 
            // lblTieuDe
            // 
            lblTieuDe.Dock = DockStyle.Fill;
            lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(25, 75, 145);
            lblTieuDe.Location = new Point(0, 0);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(984, 75);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "🎓  QUẢN LÝ THÔNG TIN SINH VIÊN";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // splitContainer
            // 
            splitContainer.BackColor = Color.White;
            splitContainer.Dock = DockStyle.Fill;
            splitContainer.FixedPanel = FixedPanel.Panel1;
            splitContainer.Location = new Point(0, 99);
            splitContainer.Name = "splitContainer";
            // 
            // splitContainer.Panel1
            // 
            splitContainer.Panel1.Controls.Add(grpThongTin);
            // 
            // splitContainer.Panel2
            // 
            splitContainer.Panel2.Controls.Add(dgvSinhVien);
            splitContainer.Panel2.Padding = new Padding(5);
            splitContainer.Size = new Size(984, 540);
            splitContainer.TabIndex = 0;
            // 
            // grpThongTin
            // 
            grpThongTin.BackColor = Color.FromArgb(248, 249, 251);
            grpThongTin.Controls.Add(lblMaSV);
            grpThongTin.Controls.Add(txtMaSV);
            grpThongTin.Controls.Add(lblHoTen);
            grpThongTin.Controls.Add(txtHoTen);
            grpThongTin.Controls.Add(lblNgaySinh);
            grpThongTin.Controls.Add(dtpNgaySinh);
            grpThongTin.Controls.Add(lblGioiTinh);
            grpThongTin.Controls.Add(rdoNam);
            grpThongTin.Controls.Add(rdoNu);
            grpThongTin.Controls.Add(lblDiemTB);
            grpThongTin.Controls.Add(txtDiemTB);
            grpThongTin.Controls.Add(btnThem);
            grpThongTin.Controls.Add(btnSua);
            grpThongTin.Controls.Add(btnXoa);
            grpThongTin.Controls.Add(btnLamMoi);
            grpThongTin.Dock = DockStyle.Fill;
            grpThongTin.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpThongTin.Location = new Point(0, 0);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Padding = new Padding(10);
            grpThongTin.Size = new Size(50, 540);
            grpThongTin.TabIndex = 0;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông Tin Sinh Viên";
            // 
            // txtMaSV
            // 
            txtMaSV.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtMaSV.Location = new Point(15, 55);
            txtMaSV.Name = "txtMaSV";
            txtMaSV.Size = new Size(80, 23);
            txtMaSV.TabIndex = 0;
            // 
            // txtHoTen
            // 
            txtHoTen.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtHoTen.Location = new Point(15, 120);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(80, 23);
            txtHoTen.TabIndex = 1;
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            dtpNgaySinh.Format = DateTimePickerFormat.Custom;
            dtpNgaySinh.MaxDate = DateTime.Today;
            dtpNgaySinh.ShowUpDown = false;
            dtpNgaySinh.Location = new Point(15, 185);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(230, 23);
            dtpNgaySinh.TabIndex = 2;
            // 
            // rdoNam
            // 
            rdoNam.AutoSize = true;
            rdoNam.Checked = true;
            rdoNam.Location = new Point(15, 250);
            rdoNam.Name = "rdoNam";
            rdoNam.Size = new Size(51, 19);
            rdoNam.TabIndex = 3;
            rdoNam.TabStop = true;
            rdoNam.Text = "Nam";
            // 
            // rdoNu
            // 
            rdoNu.AutoSize = true;
            rdoNu.Location = new Point(85, 250);
            rdoNu.Name = "rdoNu";
            rdoNu.Size = new Size(42, 19);
            rdoNu.TabIndex = 4;
            rdoNu.Text = "Nữ";
            // 
            // txtDiemTB
            // 
            txtDiemTB.Location = new Point(15, 365);
            txtDiemTB.Name = "txtDiemTB";
            txtDiemTB.Size = new Size(110, 23);
            txtDiemTB.TabIndex = 5;
            // 
            // dgvSinhVien
            // 
            dgvSinhVien.AllowUserToAddRows = false;
            dgvSinhVien.AllowUserToDeleteRows = false;
            dgvSinhVien.AutoGenerateColumns = false;
            dgvSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSinhVien.BackgroundColor = Color.White;
            dgvSinhVien.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(25, 75, 145);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvSinhVien.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvSinhVien.ColumnHeadersHeight = 32;
            dgvSinhVien.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4, dataGridViewTextBoxColumn5 });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(175, 210, 245);
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvSinhVien.DefaultCellStyle = dataGridViewCellStyle2;
            dgvSinhVien.Dock = DockStyle.Fill;
            dgvSinhVien.EnableHeadersVisualStyles = false;
            dgvSinhVien.Location = new Point(5, 5);
            dgvSinhVien.MultiSelect = false;
            dgvSinhVien.Name = "dgvSinhVien";
            dgvSinhVien.ReadOnly = true;
            dgvSinhVien.RowHeadersVisible = false;
            dgvSinhVien.RowTemplate.Height = 28;
            dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSinhVien.Size = new Size(920, 530);
            dgvSinhVien.TabIndex = 0;
            // 
            // statusStrip
            // 
            statusStrip.Items.AddRange(new ToolStripItem[] { lblTrangThai, lblTongSoSinhVien });
            statusStrip.Location = new Point(0, 639);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(984, 22);
            statusStrip.TabIndex = 2;
            // 
            // lblTrangThai
            // 
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(54, 17);
            lblTrangThai.Text = "Sẵn sàng";
            // 
            // lblTongSoSinhVien
            // 
            lblTongSoSinhVien.Name = "lblTongSoSinhVien";
            lblTongSoSinhVien.Size = new Size(915, 17);
            lblTongSoSinhVien.Spring = true;
            lblTongSoSinhVien.Text = "Tổng số sinh viên: 0";
            lblTongSoSinhVien.TextAlign = ContentAlignment.MiddleRight;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.DataPropertyName = nameof(SinhVien.MaSV);
            dataGridViewTextBoxColumn1.HeaderText = "Mã SV";
            dataGridViewTextBoxColumn1.Name = nameof(SinhVien.MaSV);
            dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.DataPropertyName = nameof(SinhVien.HoTen);
            dataGridViewTextBoxColumn2.HeaderText = "Họ Tên";
            dataGridViewTextBoxColumn2.Name = nameof(SinhVien.HoTen);
            dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.DataPropertyName = nameof(SinhVien.NgaySinh);
            dataGridViewTextBoxColumn3.HeaderText = "Ngày sinh";
            dataGridViewTextBoxColumn3.Name = nameof(SinhVien.NgaySinh);
            dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.DataPropertyName = nameof(SinhVien.GioiTinh);
            dataGridViewTextBoxColumn4.HeaderText = "Giới tính";
            dataGridViewTextBoxColumn4.Name = nameof(SinhVien.GioiTinh);
            dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn5
            // 
            dataGridViewTextBoxColumn5.DataPropertyName = nameof(SinhVien.DiemTB);
            dataGridViewTextBoxColumn5.HeaderText = "Điểm TB";
            dataGridViewTextBoxColumn5.Name = nameof(SinhVien.DiemTB);
            dataGridViewTextBoxColumn5.ReadOnly = true;
            // 
            // FrmSinhVien
            // 
            BackColor = Color.White;
            ClientSize = new Size(984, 661);
            Controls.Add(splitContainer);
            Controls.Add(pnlHeader);
            Controls.Add(statusStrip);
            Controls.Add(menuStrip);
            Font = new Font("Segoe UI", 9F);
            MainMenuStrip = menuStrip;
            MinimumSize = new Size(850, 580);
            Name = "FrmSinhVien";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý Sinh Viên";
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            pnlHeader.ResumeLayout(false);
            splitContainer.Panel1.ResumeLayout(false);
            splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer).EndInit();
            splitContainer.ResumeLayout(false);
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).EndInit();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private async Task TaiDanhSachSinhVienAsync()
        {
            try
            {
                var sinhViens = await sinhVienService.GetAllAsync();
                dgvSinhVien.DataSource = sinhViens;
                dgvSinhVien.ClearSelection();
                dgvSinhVien.CurrentCell = null;
                lblTongSoSinhVien.Text = $"Tổng số sinh viên: {sinhViens.Count}";
                lblTrangThai.Text = "Đã tải danh sách sinh viên.";
            }
            catch (SinhVienServiceException ex)
            {
                HienThiLoiDichVu(ex);
            }
        }

        private bool TryDocThongTinSinhVien(out SinhVien sinhVien)
        {
            sinhVien = new SinhVien();
            var maSinhVien = txtMaSV.Text.Trim();
            var hoTen = txtHoTen.Text.Trim();

            if (string.IsNullOrWhiteSpace(maSinhVien) || string.IsNullOrWhiteSpace(hoTen))
            {
                MessageBox.Show("Vui lòng nhập mã sinh viên và họ tên.", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            double? diemTrungBinh = null;
            if (!string.IsNullOrWhiteSpace(txtDiemTB.Text))
            {
                if (!double.TryParse(txtDiemTB.Text.Trim(), out var diem) || diem < 0 || diem > 10)
                {
                    MessageBox.Show("Điểm trung bình phải là số từ 0 đến 10.", "Dữ liệu không hợp lệ",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDiemTB.Focus();
                    return false;
                }

                diemTrungBinh = diem;
            }

            sinhVien = new SinhVien
            {
                MaSV = maSinhVien,
                HoTen = hoTen,
                NgaySinh = dtpNgaySinh.Value.Date,
                GioiTinh = rdoNam.Checked ? "Nam" : "Nữ",
                DiemTB = diemTrungBinh
            };

            return true;
        }

        private async Task ThemSinhVienAsync()
        {
            if (!TryDocThongTinSinhVien(out var sinhVien))
                return;

            try
            {
                await sinhVienService.AddAsync(sinhVien);
                await TaiDanhSachSinhVienAsync();
                LamMoiBieuMau();
                lblTrangThai.Text = "Đã thêm sinh viên.";
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Dữ liệu không hợp lệ",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SinhVienServiceException ex)
            {
                HienThiLoiDichVu(ex);
            }
        }

        private async Task CapNhatSinhVienAsync()
        {
            if (dgvSinhVien.CurrentRow?.DataBoundItem is not SinhVien sinhVienChon)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần cập nhật.", "Chưa chọn sinh viên",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!TryDocThongTinSinhVien(out var thongTinMoi))
                return;

            try
            {
                var daCapNhat = await sinhVienService.UpdateAsync(sinhVienChon.Id, thongTinMoi);
                if (!daCapNhat)
                {
                    MessageBox.Show("Sinh viên này không còn tồn tại. Danh sách sẽ được tải lại.",
                        "Không tìm thấy sinh viên", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    await TaiDanhSachSinhVienAsync();
                    LamMoiBieuMau();
                    return;
                }

                await TaiDanhSachSinhVienAsync();
                LamMoiBieuMau();
                lblTrangThai.Text = "Đã cập nhật sinh viên.";
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Dữ liệu không hợp lệ",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SinhVienServiceException ex)
            {
                HienThiLoiDichVu(ex);
            }
        }

        private async Task XoaSinhVienAsync()
        {
            if (dgvSinhVien.CurrentRow?.DataBoundItem is not SinhVien sinhVien)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa.", "Chưa chọn sinh viên",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var ketQua = MessageBox.Show(
                $"Bạn có chắc muốn xóa sinh viên {sinhVien.HoTen} ({sinhVien.MaSV}) không?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (ketQua != DialogResult.Yes)
                return;

            try
            {
                var daXoa = await sinhVienService.DeleteAsync(sinhVien.Id);
                if (!daXoa)
                {
                    MessageBox.Show("Sinh viên này không còn tồn tại trong cơ sở dữ liệu.",
                        "Không tìm thấy sinh viên", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                await TaiDanhSachSinhVienAsync();
                LamMoiBieuMau();
                lblTrangThai.Text = daXoa ? "Đã xóa sinh viên." : "Danh sách đã được làm mới.";
            }
            catch (SinhVienServiceException ex)
            {
                HienThiLoiDichVu(ex);
            }
        }

        private async Task LamMoiAsync()
        {
            await TaiDanhSachSinhVienAsync();
            LamMoiBieuMau();
        }

        private void LamMoiBieuMau()
        {
            dgvSinhVien.CurrentCell = null;
            dgvSinhVien.ClearSelection();
            txtMaSV.Clear();
            txtHoTen.Clear();
            dtpNgaySinh.Value = DateTime.Today;
            rdoNam.Checked = true;
            txtDiemTB.Clear();
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
        }

        private void HienThiSinhVienDuocChon()
        {
            if (dgvSinhVien.CurrentRow?.DataBoundItem is not SinhVien sinhVien)
            {
                btnSua.Enabled = false;
                btnXoa.Enabled = false;
                return;
            }

            txtMaSV.Text = sinhVien.MaSV;
            txtHoTen.Text = sinhVien.HoTen;
            dtpNgaySinh.Value = sinhVien.NgaySinh.Date;
            rdoNam.Checked = sinhVien.GioiTinh == "Nam";
            rdoNu.Checked = sinhVien.GioiTinh != "Nam";
            txtDiemTB.Text = sinhVien.DiemTB?.ToString() ?? string.Empty;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
        }

        private static void HienThiLoiDichVu(SinhVienServiceException exception)
        {
            MessageBox.Show(
                $"{exception.Message}\n{exception.GetBaseException().Message}",
                "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // Hàm tạo Label
        private Label TaoLabel(string text, int x, int y)
        {
            Label lbl = new Label();

            lbl.Text = text;
            lbl.Location = new Point(x, y);
            lbl.AutoSize = true;
            lbl.Font = new Font("Segoe UI", 9);

            return lbl;
        }

        // Hàm tạo Button
        private Button TaoButton(string text, Color color, int x, int y)
        {
            Button btn = new Button();

            btn.Text = text;
            btn.Location = new Point(x, y);
            btn.Size = new Size(110, 40);

            btn.BackColor = color;
            btn.ForeColor = Color.White;

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;

            btn.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;

            return btn;
        }

    }
}
