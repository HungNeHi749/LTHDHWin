using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace QLTK.DAL.Models;

public class GiaoDich
{
    [Key]
    public int Id { get; set; }

    public int SoTien { get; set; }

    [StringLength(255)]
    public string? NoiDung { get; set; }

    [Required, StringLength(10)]
    public string STK { get; set; } = "";

    public TaiKhoan TaiKhoan { get; set; } = null!;
}