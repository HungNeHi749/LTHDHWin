
using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Data;

public class QLSinhVienContext : DbContext
{
    public DbSet<SinhVien> SinhViens => Set<SinhVien>();

            protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            {
                if (!optionsBuilder.IsConfigured)
                {
                    optionsBuilder.UseSqlServer(
                        @"Server=LAPTOP-8RMS3EOI;
                          Database=QLSinhVienEF;
                          Trusted_Connection=True;
                          TrustServerCertificate=True;");
                }
            }

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                base.OnModelCreating(modelBuilder);

                modelBuilder.Entity<SinhVien>()
                    .HasIndex(sinhVien => sinhVien.MaSV)
                    .IsUnique();
            }
        }
