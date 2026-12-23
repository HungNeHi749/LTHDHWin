using Microsoft.Reporting.WinForms;
using QLTK.BLL;

namespace QLTK.UI;

public partial class FrmSaoKe : Form
{
    private readonly GiaoDichBLL gdBLL = new();
    private readonly ReportViewer reportViewer = new() { Dock = DockStyle.Fill, ProcessingMode = ProcessingMode.Local };

    public FrmSaoKe()
    {
        InitializeComponent();
        reportPanel.Controls.Add(reportViewer);
        Load += FrmSaoKe_Load;
        btnXem.Click += btnXem_Click;
    }

    private void FrmSaoKe_Load(object? sender, EventArgs e)
    {
        try
        {
            var taiKhoans = gdBLL.LayTaiKhoan();
            cboTaiKhoan.DisplayMember = nameof(TaiKhoanInfo.STK);
            cboTaiKhoan.ValueMember = nameof(TaiKhoanInfo.STK);
            cboTaiKhoan.DataSource = taiKhoans;
            btnXem.Enabled = taiKhoans.Count > 0;
        }
        catch (Exception ex)
        {
            btnXem.Enabled = false;
            HienThiLoiDuLieu("Không thể tải danh sách tài khoản.", ex);
        }
    }

    private void btnXem_Click(object? sender, EventArgs e)
    {
        if (cboTaiKhoan.SelectedItem is not TaiKhoanInfo taiKhoan)
        {
            MessageBox.Show(this, "Vui lòng chọn tài khoản!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            var giaoDiches = gdBLL.LayGiaoDichTheoTaiKhoan(taiKhoan.STK)
                .Select(g => new SaoKeDong(g.Id, g.SoTien, g.NoiDung ?? string.Empty))
                .ToList();

            reportViewer.Reset();
            reportViewer.ProcessingMode = ProcessingMode.Local;
            reportViewer.LocalReport.ReportPath = Path.Combine(AppContext.BaseDirectory, "Reports", "SaoKe.rdlc");
            reportViewer.LocalReport.DataSources.Clear();
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("SaoKeDataSet", giaoDiches));
            reportViewer.LocalReport.SetParameters(new[]
            {
                new ReportParameter("TenNganHang", taiKhoan.TenNH),
                new ReportParameter("SoTaiKhoan", taiKhoan.STK)
            });
            reportViewer.RefreshReport();
        }
        catch (Exception ex)
        {
            HienThiLoiDuLieu("Không thể tạo báo cáo sao kê.", ex);
        }
    }

    private void HienThiLoiDuLieu(string noiDung, Exception ex) =>
        MessageBox.Show(this, $"{noiDung}{Environment.NewLine}{ex.GetBaseException().Message}",
            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

    public sealed record SaoKeDong(int Id, int SoTien, string NoiDung);
}
