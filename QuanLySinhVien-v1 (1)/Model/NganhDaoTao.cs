using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLySinhVien.Model
{
    public class NganhDaoTao
    {
        public NganhDaoTao(string maNganh, string tenNganh)
        {
            MaNganh = maNganh;
            TenNganh = tenNganh;
        }

        public string MaNganh { get; set; }
        public string TenNganh { get; set; }
    }
}
