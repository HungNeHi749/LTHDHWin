using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using QLTK.DAL.Models;

namespace QLTK.DAL;

public class QLTKContext : DbContext
{
    public DbSet<TaiKhoan> TaiKhoans => Set<TaiKhoan>();
    public DbSet<GiaoDich> GiaoDiches => Set<GiaoDich>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            @"Server=LAPTOP-8RMS3EOI;Database=TestQLTK;Trusted_Connection=True;TrustServerCertificate=True;");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<GiaoDich>()
            .HasOne(g => g.TaiKhoan)
            .WithMany(t => t.GiaoDiches)
            .HasForeignKey(g => g.STK);

        modelBuilder.Entity<TaiKhoan>().HasData(
            new TaiKhoan
            {
                STK = "1111111746",
                TenNH = "VCB - Ngân hàng TMCP Ngoại thương Việt Nam",
                SoDuDauKy = 200
            },
            new TaiKhoan
            {
                STK = "1111111812",
                TenNH = "VietinBank-Ngân hàng TMCP Công Thương Việt Nam",
                SoDuDauKy = 100
            }
        );

        modelBuilder.Entity<GiaoDich>().HasData(
            new GiaoDich { Id = 1, SoTien = 100, NoiDung = "Ủng hộ miền trung", STK = "1111111746" },
            new GiaoDich { Id = 2, SoTien = -50, NoiDung = "Rút chi tiền đợt 1", STK = "1111111746" },
            new GiaoDich { Id = 3, SoTien = 120, NoiDung = "ủng hộ miền trung", STK = "1111111746" },
            new GiaoDich { Id = 4, SoTien = 80, NoiDung = "ủng hộ miền trung 812", STK = "1111111812" },
            new GiaoDich { Id = 5, SoTien = 180, NoiDung = "ủng hộ miền trung tk812", STK = "1111111812" }
        );
    }
}