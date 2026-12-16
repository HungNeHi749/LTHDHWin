using DAL.Data;
using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories;

public sealed class SinhVienRepository
{
    public async Task<List<SinhVien>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await using var context = new QLSinhVienContext();
        return await context.SinhViens
            .AsNoTracking()
            .OrderBy(sinhVien => sinhVien.MaSV)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(SinhVien sinhVien, CancellationToken cancellationToken = default)
    {
        await using var context = new QLSinhVienContext();
        context.SinhViens.Add(sinhVien);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> UpdateAsync(
        int id,
        SinhVien updatedSinhVien,
        CancellationToken cancellationToken = default)
    {
        await using var context = new QLSinhVienContext();
        var sinhVien = await context.SinhViens
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (sinhVien is null)
            return false;

        sinhVien.MaSV = updatedSinhVien.MaSV;
        sinhVien.HoTen = updatedSinhVien.HoTen;
        sinhVien.NgaySinh = updatedSinhVien.NgaySinh;
        sinhVien.GioiTinh = updatedSinhVien.GioiTinh;
        sinhVien.DiemTB = updatedSinhVien.DiemTB;

        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var context = new QLSinhVienContext();
        var sinhVien = await context.SinhViens
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (sinhVien is null)
            return false;

        context.SinhViens.Remove(sinhVien);
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
