using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using QLTK.DAL;
using QLTK.DAL.Models;

namespace QLTK.BLL;

public class GiaoDichBLL
{
    private readonly GiaoDichDAL gdDAL = new();
    private readonly TaiKhoanDAL tkDAL = new();

    public List<GiaoDichHienThi> LayDanhSachHienThi(bool chiNhanTien = false) =>
        (chiNhanTien ? LayGiaoDichNhanTien() : LayGiaoDich())
        .Select(g => new GiaoDichHienThi(
            g.Id, g.STK, g.SoTien > 0 ? "Nhận tiền" : "Rút tiền",
            Math.Abs((long)g.SoTien), g.NoiDung ?? string.Empty))
        .ToList();

    public List<GiaoDichInfo> LayGiaoDich() => TruyCapDuLieu(
        () => gdDAL.LayTatCa().Select(ToInfo).ToList(),
        "Không thể đọc danh sách giao dịch.");

    public List<GiaoDichInfo> LayGiaoDichNhanTien() => TruyCapDuLieu(
        () => gdDAL.LayTatCa()
            .Where(g => g.SoTien > 0)
            .Select(ToInfo)
            .ToList(),
        "Không thể đọc các giao dịch nhận tiền.");

    public List<GiaoDichInfo> LayGiaoDichTheoTaiKhoan(string stk)
    {
        if (string.IsNullOrWhiteSpace(stk))
            throw new ArgumentException("Vui lòng chọn tài khoản!", nameof(stk));

        return TruyCapDuLieu(
            () => gdDAL.LayTheoTaiKhoan(stk).Select(ToInfo).ToList(),
            "Không thể đọc giao dịch của tài khoản.");
    }

    public List<TaiKhoanInfo> LayTaiKhoan() => TruyCapDuLieu(
        () => tkDAL.LayTatCa()
            .Select(t => new TaiKhoanInfo(t.STK, t.TenNH, t.SoDuDauKy))
            .ToList(),
        "Không thể đọc danh sách tài khoản.");

    public decimal SoDuCuoiKy(string stk) => TruyCapDuLieu(() =>
    {
        var taiKhoan = tkDAL.LayTatCa().FirstOrDefault(t => t.STK == stk)
            ?? throw new ArgumentException("Tài khoản không tồn tại!", nameof(stk));

        return taiKhoan.SoDuDauKy +
               gdDAL.LayTheoTaiKhoan(stk).Sum(g => (decimal)g.SoTien);
    }, "Không thể tính số dư cuối kỳ.");

    public List<TaiKhoanSoDuInfo> LaySoDuCuoiKyTatCa() => TruyCapDuLieu(() =>
    {
        var taiKhoans = tkDAL.LayTatCa();
        var tongGiaoDichTheoTaiKhoan = gdDAL.LayTatCa()
            .GroupBy(g => g.STK)
            .ToDictionary(gr => gr.Key, gr => gr.Sum(g => (decimal)g.SoTien));

        return taiKhoans.Select((taiKhoan, index) =>
        {
            tongGiaoDichTheoTaiKhoan.TryGetValue(taiKhoan.STK, out var tongGiaoDich);
            return new TaiKhoanSoDuInfo(
                index + 1,
                taiKhoan.STK,
                taiKhoan.SoDuDauKy + tongGiaoDich);
        }).ToList();
    }, "Không thể tính số dư cuối kỳ.");

    public void Them(string stk, string loai, string soTien, string noiDung)
    {
        if (!int.TryParse(soTien, out int tien) || tien < 1 || tien > 100000000)
            throw new ArgumentException("Vui lòng nhập số tiền từ 1-100000000!", nameof(soTien));

        if (loai != "Nhận tiền" && loai != "Rút tiền")
            throw new ArgumentException("Loại giao dịch không hợp lệ!", nameof(loai));

        if (string.IsNullOrWhiteSpace(stk))
            throw new ArgumentException("Vui lòng chọn tài khoản!", nameof(stk));

        if (noiDung?.Length > 255)
            throw new ArgumentException("Nội dung không được vượt quá 255 ký tự!", nameof(noiDung));

        var taiKhoan = TruyCapDuLieu(
            () => tkDAL.LayTatCa().FirstOrDefault(t => t.STK == stk),
            "Không thể xác thực tài khoản.")
            ?? throw new ArgumentException("Tài khoản không tồn tại!", nameof(stk));

        if (loai == "Rút tiền")
        {
            var soDuCuoiKy = taiKhoan.SoDuDauKy + TruyCapDuLieu(
                () => gdDAL.LayTheoTaiKhoan(stk).Sum(g => (decimal)g.SoTien),
                "Không thể kiểm tra số dư tài khoản.");

            if (tien > soDuCuoiKy)
                throw new InvalidOperationException("Tài khoản không đủ số tiền để rút!");
        }

        TruyCapDuLieu(() =>
        {
            gdDAL.Them(new GiaoDich
            {
                STK = stk,
                SoTien = loai == "Rút tiền" ? -tien : tien,
                NoiDung = string.IsNullOrWhiteSpace(noiDung) ? null : noiDung.Trim()
            });
            return true;
        }, "Không thể lưu giao dịch.");
    }

    private static T TruyCapDuLieu<T>(Func<T> thaoTac, string thongBao)
    {
        try
        {
            return thaoTac();
        }
        catch (SqlException ex)
        {
            throw new LoiTruyCapDuLieuException(thongBao, ex);
        }
        catch (DbUpdateException ex)
        {
            throw new LoiTruyCapDuLieuException(thongBao, ex);
        }
    }

    private static GiaoDichInfo ToInfo(GiaoDich giaoDich) =>
        new(giaoDich.Id, giaoDich.SoTien, giaoDich.NoiDung, giaoDich.STK);
}

public sealed class LoiTruyCapDuLieuException(string message, Exception innerException)
    : Exception(message, innerException);

public sealed record GiaoDichInfo(int Id, int SoTien, string? NoiDung, string STK);

public sealed record TaiKhoanInfo(string STK, string TenNH, decimal SoDuDauKy);

public sealed record TaiKhoanSoDuInfo(int STT, string STK, decimal SoDuCuoiKy);

public sealed record GiaoDichHienThi(int Id, string STK, string LoaiGD, long SoTien, string NoiDung);
