using QuanLySinhVien.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLySinhVien.UI
{
    public partial class FormSinhVien_Add : Form
    {
        public FormSinhVien_Add()
        {
            InitializeComponent();

            // Nạp danh sách sách ngành đào tạo
            var lstNganh = Program.DaoNDT.SelectAll();
            cbxNganhDaoTao.DisplayMember = "TenNganh";
            cbxNganhDaoTao.DataSource = lstNganh;
        }

        private void btnDongY_Click(object sender, EventArgs e)
        {
            #region 1. Tạo đối tượng SinhVien từ GUI
            var maSinhVien = txtMaSinhVien.Text;
            var hoTen = txtHoTen.Text;
            var gioiTinh = chkGioiTinhNam.Checked;

            DateTime? ngaySinh = null;
            if (dtpNgaySinh.Checked)
                ngaySinh = dtpNgaySinh.Value;

            string maNganhDaoTao = null;
            if (cbxNganhDaoTao.SelectedItem != null)
                maNganhDaoTao = ((NganhDaoTao)cbxNganhDaoTao.SelectedItem).MaNganh;

            var ghiChu = txtGhiChu.Text;
            #endregion

            // 2. Thực hiện insert đối tượng này vào nguồn DL
            Program.DaoSV.ThemMoi(maSinhVien, hoTen, gioiTinh, ngaySinh, maNganhDaoTao, ghiChu);

            // 3. Đóng cửa sổ này
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
