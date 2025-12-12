using Dapper;
using QuanLySinhVien.DAO.Services;
using QuanLySinhVien.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLySinhVien.DAO
{
    public class SinhVienDAO : BaseDAO, ISinhVienDAO
    {
        public SinhVienDAO(String connectionString) : base(connectionString) { }

        public List<SinhVien> SelectAll()
        {
            var cnn = GetConnection();

            string sql = @"
SELECT        MaSinhVien, HoTen, GioiTinhNam, NgaySinh, MaNganhDaoTao, GhiChu
FROM            SinhVien
ORDER BY HoTen";

            var lst = cnn.Query<SinhVien>(sql).ToList();
            
            return lst;
        }

        public void ThemMoi(SinhVien sv)
        {
            var cnn = GetConnection();

            string sql = @"
INSERT INTO SinhVien
    (MaSinhVien, HoTen, GioiTinhNam, GhiChu, MaNganhDaoTao, NgaySinh)
VALUES  
	(@MaSinhVien, @HoTen, @GioiTinhNam, @GhiChu, @MaNganhDaoTao, @NgaySinh)
";

            cnn.Execute(sql, sv);
        }

        public void ThemMoi(string maSinhVien, string hoTen, bool gioiTinhNam, DateTime? ngaySinh, string maNganh, string ghiChu)
        {
            var cnn = GetConnection();

            string sql = @"
INSERT INTO SinhVien
    (MaSinhVien, HoTen, GioiTinhNam, GhiChu, MaNganhDaoTao, NgaySinh)
VALUES  
	(@MaSinhVien, @HoTen, @GioiTinhNam, @GhiChu, @MaNganhDaoTao, @NgaySinh)
";

            // lớp có các thuộc tính TRÙNG TÊN VỚI CÁC TÊN ĐỐI SỐ TRONG câu lệnh sql
            var lstParams = new { 
                MaSinhVien = maSinhVien,
                HoTen = hoTen,
                GioiTinhNam = gioiTinhNam,
                NgaySinh = ngaySinh,
                MaNganhDaoTao = maNganh,
                GhiChu = ghiChu
            };

            cnn.Execute(sql, lstParams);

            //cnn.Execute(sql, new { maSinhVien = maSinhVien, HoTen = hoTen});
        }

        public void Xoa(string maSinhVien)
        {
            var cnn = GetConnection();

            string sql = "DELETE FROM SinhVien WHERE MaSinhVien = @MaSinhVien";

            cnn.Execute(sql, new { MaSinhVien = maSinhVien });
        }
        // 1. Hàm lấy thông tin 1 sinh viên dựa vào Mã
        public SinhVien GetByMa(string maSinhVien)
        {
            var cnn = GetConnection();
            string sql = "SELECT * FROM SinhVien WHERE MaSinhVien = @MaSinhVien";
            // QuerySingleOrDefault nghĩa là chỉ lấy 1 dòng hoặc null nếu không thấy
            return cnn.QuerySingleOrDefault<SinhVien>(sql, new { MaSinhVien = maSinhVien });
        }

        // 2. Hàm cập nhật thông tin (Update)
        public void CapNhat(SinhVien sv)
        {
            var cnn = GetConnection();
            string sql = @"
        UPDATE SinhVien 
        SET HoTen = @HoTen, 
            GioiTinhNam = @GioiTinhNam, 
            NgaySinh = @NgaySinh, 
            MaNganhDaoTao = @MaNganhDaoTao, 
            GhiChu = @GhiChu
        WHERE MaSinhVien = @MaSinhVien";

            cnn.Execute(sql, sv);
        }
    }
}
