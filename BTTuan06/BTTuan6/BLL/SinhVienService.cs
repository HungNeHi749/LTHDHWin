using DAL.Models;
using DAL.Repositories;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace BLL;

public sealed class SinhVienServiceException : Exception
{
    public SinhVienServiceException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}

public sealed class SinhVienService
{
    private readonly SinhVienRepository repository;

    public SinhVienService()
        : this(new SinhVienRepository())
    {
    }

    public SinhVienService(SinhVienRepository repository)
    {
        this.repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public async Task<List<SinhVien>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await repository.GetAllAsync(cancellationToken);
        }
        catch (SqlException ex)
        {
            throw new SinhVienServiceException("Không thể tải danh sách sinh viên.", ex);
        }
    }

    public async Task AddAsync(SinhVien sinhVien, CancellationToken cancellationToken = default)
    {
        Validate(sinhVien);

        try
        {
            await repository.AddAsync(sinhVien, cancellationToken);
        }
        catch (DbUpdateException ex)
        {
            throw new SinhVienServiceException("Không thể thêm sinh viên. Mã sinh viên có thể đã tồn tại.", ex);
        }
        catch (SqlException ex)
        {
            throw new SinhVienServiceException("Không thể thêm sinh viên do lỗi cơ sở dữ liệu.", ex);
        }
    }

    public async Task<bool> UpdateAsync(
        int id,
        SinhVien sinhVien,
        CancellationToken cancellationToken = default)
    {
        Validate(sinhVien);

        try
        {
            return await repository.UpdateAsync(id, sinhVien, cancellationToken);
        }
        catch (DbUpdateException ex)
        {
            throw new SinhVienServiceException("Không thể cập nhật sinh viên. Mã sinh viên có thể đã tồn tại.", ex);
        }
        catch (SqlException ex)
        {
            throw new SinhVienServiceException("Không thể cập nhật sinh viên do lỗi cơ sở dữ liệu.", ex);
        }
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            return await repository.DeleteAsync(id, cancellationToken);
        }
        catch (DbUpdateException ex)
        {
            throw new SinhVienServiceException("Không thể xóa sinh viên.", ex);
        }
        catch (SqlException ex)
        {
            throw new SinhVienServiceException("Không thể xóa sinh viên do lỗi cơ sở dữ liệu.", ex);
        }
    }

    private static void Validate(SinhVien sinhVien)
    {
        ArgumentNullException.ThrowIfNull(sinhVien);

        if (string.IsNullOrWhiteSpace(sinhVien.MaSV))
            throw new ArgumentException("Mã sinh viên không được để trống.", nameof(sinhVien));

        if (string.IsNullOrWhiteSpace(sinhVien.HoTen))
            throw new ArgumentException("Họ tên không được để trống.", nameof(sinhVien));

        if (sinhVien.NgaySinh.Date > DateTime.Today)
            throw new ArgumentException("Ngày sinh không được nằm trong tương lai.", nameof(sinhVien));

        if (sinhVien.GioiTinh is not "Nam" and not "Nữ")
            throw new ArgumentException("Giới tính không hợp lệ.", nameof(sinhVien));

        if (sinhVien.DiemTB is < 0 or > 10)
            throw new ArgumentOutOfRangeException(nameof(sinhVien), "Điểm trung bình phải nằm trong khoảng 0 đến 10.");
    }
}
