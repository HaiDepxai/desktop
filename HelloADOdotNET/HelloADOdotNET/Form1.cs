using HelloADOdotNET.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HelloADOdotNET
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // HÀM LẤY CONNECTION DÙNG CHUNG
        private DbConnection GetConnection()
        {
            var cnn = new SqlConnection();
            cnn.ConnectionString =
                @"Data Source=DESKTOP-FF1278R\SQLEXPRESS;
                  Initial Catalog=SinhVienDB;
                  Integrated Security=True;";
            return cnn;
        }

        private void btnSelectMulti_Click(object sender, EventArgs e)
        {
            // 1. Tạo connection
            using (DbConnection cnn = GetConnection())
            {
                cnn.Open();

                // 2. Tạo DbCommand
                using (DbCommand cmd = cnn.CreateCommand())
                {
                    cmd.CommandText = @"
                        SELECT   MaSinhVien, HoTen, GioiTinhNam, NgaySinh, MaNganhDaoTao, GhiChu
                        FROM     SinhVien
                        ORDER BY HoTen";
                    cmd.CommandType = CommandType.Text;   // dùng câu SQL thường, KHÔNG phải stored procedure

                    // 3. Thực thi truy vấn
                    using (DbDataReader dr = cmd.ExecuteReader())
                    {
                        // 4. Khai thác kết quả truy vấn
                        List<SinhVien> lst = new List<SinhVien>();

                        while (dr.Read())
                        {
                            string maSinhVien = dr.GetString(0);
                            string hoTen = dr.GetString(1);
                            bool gioiTinhNam = dr.GetBoolean(2);

                            DateTime? ngaySinh = null;
                            if (!dr.IsDBNull(3))
                                ngaySinh = dr.GetDateTime(3);

                            string maNganhDaoTao = dr.GetString(4);
                            string ghiChu = dr.IsDBNull(5) ? null : dr.GetString(5);

                            SinhVien sv = new SinhVien()
                            {
                                MaSinhVien = maSinhVien,
                                HoTen = hoTen,
                                GioiTinhNam = gioiTinhNam,
                                NgaySinh = ngaySinh,
                                GhiChu = ghiChu,
                                MaNganhDaoTao = maNganhDaoTao
                            };

                            lst.Add(sv);
                        }

                        grid.AutoGenerateColumns = true;
                        grid.DataSource = lst;
                    }
                }
            }
        }

        private void btnSelectOneValue_Click(object sender, EventArgs e)
        {
            using (DbConnection cnn = GetConnection())
            {
                using (DbCommand cmd = cnn.CreateCommand())
                {
                    cmd.CommandText =
                        "SELECT MIN(NgaySinh) FROM SinhVien WHERE NgaySinh IS NOT NULL";
                    cmd.CommandType = CommandType.Text;

                    cnn.Open();
                    object oMinNgaySinh = cmd.ExecuteScalar();

                    DateTime ngaySinh = DateTime.MinValue;
                    if (oMinNgaySinh != DBNull.Value)
                        ngaySinh = (DateTime)oMinNgaySinh;

                    MessageBox.Show(ngaySinh.ToString());
                }
            }
        }

        private void AddParam(DbCommand cmd, String paramName, DbType type, object value)
        {
            var param = cmd.CreateParameter();
            param.ParameterName = paramName;
            param.DbType = type;
            param.Value = value;

            cmd.Parameters.Add(param);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            using (DbConnection cnn = GetConnection())
            {
                using (DbCommand cmd = cnn.CreateCommand())
                {
                    cmd.CommandText = "DELETE FROM SinhVien WHERE MaSinhVien = @MaSinhVien";
                    AddParam(cmd, "@MaSinhVien", DbType.String, txtMaSinhVien.Text.Trim());

                    cnn.Open();
                    int soDongBiAnhHuong = cmd.ExecuteNonQuery();

                    MessageBox.Show("Đã xóa được " + soDongBiAnhHuong + " dòng!");
                }
            }
        }
    }
}
