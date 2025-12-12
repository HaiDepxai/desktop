using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLySinhVien_DesktopApp.Model
{
    public class NganhDaoTao
    {
        // Mã ngành, Tên ngành
        public string MaNganhDaoTao { get; set; }

        public string TenNganhDaoTao { get; set; }

        public string ThongTin
        {
            get { return TenNganhDaoTao + " - " + MaNganhDaoTao; }
        }
    }
}
