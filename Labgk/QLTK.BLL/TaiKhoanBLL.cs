namespace QLTK.BLL;

public class TaiKhoanBLL
{
    private readonly GiaoDichBLL giaoDichBLL = new();

    public decimal SoDuCuoiKy(string stk) => giaoDichBLL.SoDuCuoiKy(stk);

    public List<TaiKhoanSoDuInfo> LaySoDuCuoiKyTatCa() => giaoDichBLL.LaySoDuCuoiKyTatCa();
}
