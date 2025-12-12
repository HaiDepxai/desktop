using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLySinhVien.UI
{
    public static class HamMoRong
    {
        public static void ThietLapThuocTinhMacDinh(this DataGridView grid, bool choPhepThemRecordMoi = true)
        {
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = choPhepThemRecordMoi;
            grid.AllowUserToDeleteRows = false;
        }
    }
}
