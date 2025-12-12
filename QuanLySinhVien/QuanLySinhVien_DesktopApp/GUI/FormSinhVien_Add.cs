using QuanLySinhVien_DesktopApp.DAO;
using QuanLySinhVien_DesktopApp.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLySinhVien_DesktopApp.GUI
{
    public partial class FormSinhVien_Add : Form
    {
        public FormSinhVien_Add()
        {
            InitializeComponent();

            #region 1. Đọc danh sách ngành đào tạo
            //var daoNDT = new NganhDaoTaoDAO();
            //daoNDT.SetFileName("\\Your\\Real\\Path\\to\\NDT.txt");

            //List<NganhDaoTao> lstNganh = daoNDT.SelectAll();
            List<NganhDaoTao> lstNganh = Program.daoNganh.SelectAll();
            #endregion

            #region 2. Trình bày lên cbxNganhDaoTao
            cbxNganhDaoTao.DisplayMember = "ThongTin";
            cbxNganhDaoTao.DataSource = lstNganh;
            #endregion
        }

        private void btnBoQua_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnDongY_Click(object sender, EventArgs e)
        {
            #region 1. Thu thập dữ liệu trên GUI
            string maSinhVien = txtMaSinhVien.Text;

            string maNganh;
            if (cbxNganhDaoTao.SelectedItem == null)
                maNganh = null;
            else
            {
                maNganh = (cbxNganhDaoTao.SelectedItem as NganhDaoTao).MaNganhDaoTao;
            }

            string hoTen = txtHoTen.Text;
            bool gioiTinhNam = chkGioiTinhNam.Checked;
            DateTime ngaySinh = dtpNgaySinh.Value;
            string ghiChu = txtGhiChu.Text;
            #endregion

            #region 2. Tạo đối tượng SinhVien -> sv
            SinhVien sv = new SinhVien()
            {
                MaSinhVien = maSinhVien,
                MaNganhDaoTao = maNganh,
                HoTen = hoTen,
                GioiTinhNam = gioiTinhNam,
                NgaySinh = ngaySinh,
                GhiChu = ghiChu
            };
            #endregion

            #region 3. Thực hiện lưu vào nguồn dữ liệu ===> SinhVienDAO thực hiện
            //var daoSV = new SinhVienDAO();
            // var daoSV = Program.getSinhVienDAO();
            Program.daoSV.Insert(sv);
            #endregion

            #region 4. Đóng form
            this.DialogResult = DialogResult.OK;
            this.Close();
            #endregion
        }
    }
}
