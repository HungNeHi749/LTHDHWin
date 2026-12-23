using QLTK.BLL;

namespace QLTK.UI
{
    public partial class frmQuanLyGiaoDich : Form
    {
        private readonly GiaoDichBLL gdBLL = new();

        public frmQuanLyGiaoDich()
        {
            InitializeComponent();
            Load += frmQuanLyGiaoDich_Load;
            btnThem.Click += btnThem_Click;
            mnuGuiTien.Click += mnuGuiTien_Click;
            mnuSoDu.Click += mnuSoDu_Click;
            mnuBaoCao.Click += mnuBaoCao_Click;
        }

        private void frmQuanLyGiaoDich_Load(object? sender, EventArgs e)
        {
            try
            {
                var taiKhoans = gdBLL.LayTaiKhoan();
                cboTaiKhoan.DisplayMember = nameof(TaiKhoanInfo.STK);
                cboTaiKhoan.ValueMember = nameof(TaiKhoanInfo.STK);
                cboTaiKhoan.DataSource = taiKhoans;
                if (taiKhoans.Count > 0)
                    cboTaiKhoan.SelectedIndex = 0;

                btnThem.Enabled = taiKhoans.Count > 0;
                cboLoaiGiaoDich.SelectedIndex = cboLoaiGiaoDich.Items.Count > 0 ? 0 : -1;
                dgvGiaoDich.AutoGenerateColumns = false;
                NapGiaoDich();
            }
            catch (LoiTruyCapDuLieuException ex)
            {
                btnThem.Enabled = false;
                HienThiLoiDuLieu("Không thể tải dữ liệu từ cơ sở dữ liệu.", ex);
            }
            catch (InvalidOperationException ex)
            {
                btnThem.Enabled = false;
                HienThiLoiDuLieu("Không thể khởi tạo dữ liệu giao dịch.", ex);
            }
        }

        private void NapGiaoDich()
        {
            GanDuLieuGiaoDich(gdBLL.LayDanhSachHienThi());
        }

        private void GanDuLieuGiaoDich(IEnumerable<GiaoDichHienThi> giaoDiches)
        {
            dgvGiaoDich.DataSource = giaoDiches.ToList();
            dgvGiaoDich.ClearSelection();
        }

        private void btnThem_Click(object? sender, EventArgs e)
        {
            if (cboTaiKhoan.SelectedValue is not string stk)
            {
                MessageBox.Show(this, "Vui lòng chọn tài khoản!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboLoaiGiaoDich.SelectedItem is not string loai)
            {
                MessageBox.Show(this, "Vui lòng chọn loại giao dịch!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                gdBLL.Them(stk, loai, txtSoTien.Text.Trim(), txtNoiDung.Text.Trim());
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(this, ex.Message, "Thông tin chưa hợp lệ",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(this, ex.Message, "Không thể thực hiện giao dịch",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            catch (LoiTruyCapDuLieuException ex)
            {
                HienThiLoiDuLieu("Không thể lưu giao dịch.", ex);
                return;
            }

            MessageBox.Show(this, "Thêm mới giao dịch thành công!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            try
            {
                NapGiaoDich();
                DatLaiTruongNhap();
            }
            catch (LoiTruyCapDuLieuException ex)
            {
                DatLaiTruongNhap();
                HienThiLoiDuLieu("Giao dịch đã được lưu nhưng không thể tải lại danh sách.", ex);
            }
        }

        private void dgvGiaoDich_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvGiaoDich.Rows[e.RowIndex].DataBoundItem is not GiaoDichHienThi giaoDich)
                return;

            cboTaiKhoan.SelectedValue = giaoDich.STK;
            cboLoaiGiaoDich.SelectedItem = giaoDich.LoaiGD;
            txtSoTien.Text = giaoDich.SoTien.ToString();
            txtNoiDung.Text = giaoDich.NoiDung;
        }

        private void mnuGuiTien_Click(object? sender, EventArgs e)
        {
            try
            {
                GanDuLieuGiaoDich(gdBLL.LayDanhSachHienThi(true));
            }
            catch (LoiTruyCapDuLieuException ex)
            {
                HienThiLoiDuLieu("Không thể tải các giao dịch nhận tiền.", ex);
            }
        }

        private void mnuSoDu_Click(object? sender, EventArgs e)
        {
            try
            {
                var lines = gdBLL.LaySoDuCuoiKyTatCa()
                    .Select(t => $"{t.STT}. TK {t.STK} - SĐCK: {t.SoDuCuoiKy:N0}");
                var message = "Số dư cuối kỳ:" + Environment.NewLine + string.Join(Environment.NewLine, lines);
                MessageBox.Show(this, message, "Số dư cuối kỳ",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (LoiTruyCapDuLieuException ex)
            {
                HienThiLoiDuLieu("Không thể tính số dư cuối kỳ.", ex);
            }
        }

        private void mnuBaoCao_Click(object? sender, EventArgs e)
        {
            using var form = new FrmSaoKe();
            form.ShowDialog(this);
        }

        private void DatLaiTruongNhap()
        {
            txtSoTien.Clear();
            txtNoiDung.Clear();
            if (cboTaiKhoan.Items.Count > 0)
                cboTaiKhoan.SelectedIndex = 0;
            if (cboLoaiGiaoDich.Items.Count > 0)
                cboLoaiGiaoDich.SelectedIndex = 0;
        }

        private void HienThiLoiDuLieu(string noiDung, Exception ex)
        {
            MessageBox.Show(this, $"{noiDung}{Environment.NewLine}{ex.GetBaseException().Message}",
                "Lỗi cơ sở dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

}
