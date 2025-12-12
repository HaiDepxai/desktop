using QuanLySinhVien.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLySinhVien
{
    public partial class FormSinhVien_List : Form
    {
        public FormSinhVien_List()
        {
            InitializeComponent();

            //colMaNganhDaoTao.DataPropertyName = "MaNganhDaoTao";
            
            HamMoRong.ThietLapThuocTinhMacDinh(gridSinhVien, false);

            gridSinhVien.ThietLapThuocTinhMacDinh(false); // sugar-syntax của cách viết trên
        }

        private void btnNapDanhSach_Click(object sender, EventArgs e)
        {
            bsSinhVien.DataSource = Program.DaoSV.SelectAll();

            gridSinhVien.AutoGenerateColumns = false;
            gridSinhVien.DataSource = bsSinhVien;
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            // 1. Khởi tạo form xóa
            FormSinhVien_Xoa frm = new FormSinhVien_Xoa();

            // 2. Hiển thị form xóa lên
            frm.ShowDialog();

            // 3. Kiểm tra nếu xóa thành công (DialogResult là OK)
            if (frm.DialogResult == DialogResult.OK)
            {
                // Tự động bấm nút "Nạp danh sách" để làm mới lại bảng dữ liệu
                btnNapDanhSach.PerformClick();
            }
        }

        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            var frm = new FormSinhVien_Add();
            frm.ShowDialog();

            if (frm.DialogResult == DialogResult.OK)
            {
                btnNapDanhSach.PerformClick();
            }    
        }
    }
}
