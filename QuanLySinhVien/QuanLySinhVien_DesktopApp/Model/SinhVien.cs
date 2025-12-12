using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLySinhVien_DesktopApp.Model
{
    public class SinhVien
    {
        // Mã sinh viên, Mã ngành đào tạo, Họ tên, Giới tính, Ngày sinh, Ghi chú
        public String MaSinhVien { get; set; }

        public String MaNganhDaoTao { get; set; }

        public String HoTen { get; set; }

        public bool GioiTinhNam { get; set; }

        public DateTime NgaySinh { get; set; }

        public String GhiChu { get; set; }

        public String ThongTinTomTat
        {
            get
            {
                return String.Format("{0} ({1})", this.HoTen, this.MaSinhVien);
            }
        }

        public override string ToString()
        {
            return this.MaSinhVien + " - " + this.HoTen + " - " + this.GioiTinhNam;
        }
    }
}
