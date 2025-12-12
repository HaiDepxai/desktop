using System;
using System.Windows.Forms;
using QuanLySinhVien.Model; // Nhớ using Model để dùng class SinhVien

namespace QuanLySinhVien
{
    public partial class FormSinhVien_Edit : Form
    {
        // Biến lưu mã sinh viên cần sửa
        private string _maSinhVien;

        // Sửa hàm khởi tạo để nhận Mã sinh viên truyền vào
        public FormSinhVien_Edit(string maSinhVien)
        {
            InitializeComponent();
            _maSinhVien = maSinhVien; // Lưu lại mã để dùng
        }

        // Sự kiện Form Load (khi form vừa mở lên)
        private void FormSinhVien_Edit_Load(object sender, EventArgs e)
        {
            // 1. Lấy thông tin sinh viên từ CSDL lên
            SinhVien sv = Program.DaoSV.GetByMa(_maSinhVien);

            if (sv == null)
            {
                MessageBox.Show("Không tìm thấy sinh viên này!");
                this.Close();
                return;
            }

            // 2. Đổ dữ liệu vào các ô
            txtMaSinhVien.Text = sv.MaSinhVien;
            txtHoTen.Text = sv.HoTen;
            chkGioiTinh.Checked = sv.GioiTinhNam;
            dtpNgaySinh.Value = sv.NgaySinh ?? DateTime.Now; // Nếu null thì lấy ngày hiện tại
            txtMaNganh.Text = sv.MaNganhDaoTao;
            txtGhiChu.Text = sv.GhiChu;
        }

        // Sự kiện nút Lưu (Đồng ý)
        private void btnDongY_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Gom dữ liệu từ giao diện vào đối tượng SinhVien
                SinhVien sv = new SinhVien();
                sv.MaSinhVien = txtMaSinhVien.Text; // Mã này không đổi
                sv.HoTen = txtHoTen.Text;
                sv.GioiTinhNam = chkGioiTinh.Checked;
                sv.NgaySinh = dtpNgaySinh.Value;
                sv.MaNganhDaoTao = txtMaNganh.Text;
                sv.GhiChu = txtGhiChu.Text;

                // 2. Gọi hàm Cập nhật bên DAO
                Program.DaoSV.CapNhat(sv);

                MessageBox.Show("Cập nhật thành công!", "Thông báo");
                this.DialogResult = DialogResult.OK; // Báo OK để form danh sách biết
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // Nút Bỏ qua
        private void btnBoQua_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}