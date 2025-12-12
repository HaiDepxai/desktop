using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLySv_DestopApp.Model
{
    public class SinhVien
    {
        public String MaSinhVien { get; set; }
        public String MaNganhDaoTao { get; set; }
        public String HoTen { get; set; }
        public bool GioiTinhNam { get; set; }
        public DateTime NgaySinh { get; set; }
        public String GhiChu { get; set; }
        public String ThongTinTomTat
        { get { return String.Format("{0}({1})", this.HoTen, this.MaSinhVien);
            }
        }
        public override string ToString()
        {
            return this.MaSinhVien+ " - " +this.HoTen+ " - "+ this.GioiTinhNam;
        }

    }
}
