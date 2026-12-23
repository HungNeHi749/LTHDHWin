using QLTK.DAL;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using QLTK.DAL.Models;

namespace QLTK.DAL;

public class GiaoDichDAL
{
    public List<GiaoDich> LayTatCa()
    {
        using var db = new QLTKContext();
        return db.GiaoDiches.AsNoTracking().OrderBy(g => g.Id).ToList();
    }

    public List<GiaoDich> LayTheoTaiKhoan(string stk)
    {
        using var db = new QLTKContext();
        return db.GiaoDiches.AsNoTracking()
            .Where(g => g.STK == stk)
            .OrderBy(g => g.Id)
            .ToList();
    }

    public void Them(GiaoDich gd)
    {
        using var db = new QLTKContext();
        db.GiaoDiches.Add(gd);
        db.SaveChanges();
    }
}