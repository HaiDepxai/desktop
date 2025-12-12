using QuanLySinhVien_DesktopApp.DAO;
using QuanLySinhVien_DesktopApp.GUI;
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

namespace QuanLySinhVien_DesktopApp
{
    public partial class FormSinhVien_List : Form
    {
        public FormSinhVien_List()
        {
            InitializeComponent();
        }

        private void btnNapDanhSach_Click(object sender, EventArgs e)
        {
            #region 1. lstSV = đọc danh sách sinh viên từ nguồn dữ liệu
            // SinhVienDAO daoSV = new SinhVienDAO();
            //daoSV.SetFileName(@"D:\\c#\\QuanLySinhVien-v0\\QuanLySinhVien_DesktopApp\\SinhVien.txt");

            //List<SinhVien> lstSV = daoSV.SelectAll();
            List<SinhVien> lstSV = Program.daoSV.SelectAll();
            #endregion

            #region 2. trình bày lst lên lbxSinhVien
            bsSinhVien.DataSource = lstSV;


            lbxSinhVien.DisplayMember = "ThongTinTomTat";
            lbxSinhVien.DataSource = bsSinhVien;
            gridSinhVien.AutoGenerateColumns = true;
            gridSinhVien.DataSource = bsSinhVien;
         
            #endregion

            #region 3. hiển thị thông tin thống kê
            lblThongKe.Text = string.Format("Danh sách có {0} sinh viên", bsSinhVien.Count);
            #endregion
        }

        private void bsSinhVien_CurrentChanged(object sender, EventArgs e)
        {
            #region 1. SinhVien svDangChon = Xác định sinh viên đang chọn
            SinhVien svDangChon;
            if (bsSinhVien.Current == null)
                svDangChon = null;
            else
                svDangChon = bsSinhVien.Current as SinhVien;
            #endregion

            #region 2. Trình bày thông tin chi tiết của sinh viên (nếu có)
            if (svDangChon == null)
                txtChiTietSinhVien.Text = "?";
            else
                txtChiTietSinhVien.Text = svDangChon.ThongTinTomTat + "\r\n" + svDangChon.MaNganhDaoTao;
            #endregion
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            #region 1. SinhVien svDangChon = Xác định sinh viên đang chọn
            SinhVien svDangChon;
            if (bsSinhVien.Current == null)
                svDangChon = null;
            else
                svDangChon = bsSinhVien.Current as SinhVien;
            #endregion

            if (svDangChon == null)
            {
                MessageBox.Show("Phải chọn sinh viên để xoá!", "Thông báo");
                return;
            }

            #region 2. Yêu cầu người dùng xác nhận xoá
            var kq = MessageBox.Show("Bạn có chắc chắn muốn xoá sinh viên đang chọn không?", "Chú ý", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq != DialogResult.Yes)
                return;
            #endregion

            #region 3. Thực hiện xoá
            bsSinhVien.RemoveCurrent();
            //var dao = new SinhVienDAO();
            //dao.SaveList(bsSinhVien.DataSource as List<SinhVien>);
            Program.daoSV.SaveList(bsSinhVien.DataSource as List<SinhVien>);
            #endregion

            #region 4. Nạp lại danh sách
            btnNapDanhSach_Click(null, null);
            #endregion
        }

        private void btnTaoMoi_Click(object sender, EventArgs e)
        {
            var frm = new FormSinhVien_Add();
            frm.StartPosition = FormStartPosition.CenterParent;
            frm.MinimizeBox = false;
            frm.MaximizeBox = false;

            frm.ShowDialog();

            if (frm.DialogResult == DialogResult.OK)
            {
                // Nạp lại danh sách
                btnNapDanhSach_Click(null, null);
            }
        }

        private void gridSinhVien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
