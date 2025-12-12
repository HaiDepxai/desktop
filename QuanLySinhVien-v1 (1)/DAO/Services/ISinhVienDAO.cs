using QuanLySinhVien.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLySinhVien.DAO.Services
{
    public interface ISinhVienDAO
    {
        List<SinhVien> SelectAll();

        void ThemMoi(SinhVien sv);

        void ThemMoi(String maSinhVien, String hoTen, bool gioiTinhNam, DateTime? ngaySinh, string maNganh, string ghiChu);

        void Xoa(String maSinhVien);
        SinhVien GetByMa(string maSinhVien);
        void CapNhat(SinhVien sv);
    }
}
