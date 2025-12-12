using QuanLySinhVien_DesktopApp.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLySinhVien_DesktopApp.DAO
{
    public class SinhVienDAO
    {
        //private static String FILE_NAME = "C:\\Users\\nvtrung\\source\\repos\\2025-2026\\C3\\StudentManager\\StudentManagerWin\\SinhVien.txt";
        private String FILE_NAME = "C:\\Users\\nvtrung\\source\\repos\\2025-2026\\C3\\StudentManager\\StudentManagerWin\\SinhVien.txt";

        public void SetFileName(String fileName)
        {
            FILE_NAME = fileName;
        }

        public SinhVienDAO()
        {
            ////
        }

        public List<SinhVien> SelectAll()
        {
            var lst = new List<SinhVien>();

            StreamReader sr = new StreamReader(FILE_NAME);

            while (true)
            {
                var line = sr.ReadLine();
                if (line == null)
                    break;

                var info = line.Split(',');
                // Mã sinh viên, Mã ngành đào tạo, Họ tên, Giới tính, Ngày sinh, Ghi chú
                String maSinhVien = info[0];
                String maNganh = info[1];
                String hoTen = info[2];
                bool gioiTinhNam = info[3].ToUpper() == "NAM";
                DateTime ngaySinh = DateTime.ParseExact(info[4], "dd/MM/yyyy", null);
                String ghiChu = info[5];
                SinhVien sv = new SinhVien
                {
                    MaSinhVien = maSinhVien,
                    HoTen = hoTen,
                    MaNganhDaoTao = maNganh,
                    GioiTinhNam = gioiTinhNam,
                    NgaySinh = ngaySinh,
                    GhiChu = ghiChu
                };

                lst.Add(sv);
            }

            sr.Close();

            return lst;
        }

        public void SaveList(List<SinhVien> lst)
        {
            // Ghi nội dung danh sách lst xuống file
            String noiDung = "";
            foreach (SinhVien x in lst)
            {
                if (noiDung == "")
                    noiDung += String.Format("{0},{1},{2},{3},{4},{5}",
                    x.MaSinhVien,
                    x.MaNganhDaoTao,
                    x.HoTen,
                    x.GioiTinhNam ? "Nam" : "Nữ",
                    x.NgaySinh.ToString("dd/MM/yyyy"),
                    x.GhiChu);
                else
                    noiDung += String.Format("\r\n{0},{1},{2},{3},{4},{5}",
                        x.MaSinhVien,
                        x.MaNganhDaoTao,
                        x.HoTen,
                        x.GioiTinhNam ? "Nam" : "Nữ",
                        x.NgaySinh.ToString("dd/MM/yyyy"),
                        x.GhiChu);
            }

            System.IO.File.WriteAllText(FILE_NAME, noiDung);

        }

        private void AppendLineConditionally(string filePath, string lineToAppend)
        {
            try
            {
                // Mở file để append (tham số 'true').
                // Khối 'using' đảm bảo file được đóng lại an toàn.
                using (StreamWriter sw = new StreamWriter(filePath, true))
                {
                    // Kiểm tra xem file có rỗng không *trước khi* ghi
                    // Bằng cách xem độ dài của stream (BaseStream).
                    if (sw.BaseStream.Length > 0)
                    {
                        // File không rỗng, thêm một dòng mới (\r\n)
                        // để tách biệt nội dung cũ và mới.
                        sw.WriteLine();
                    }

                    // Luôn luôn ghi dòng nội dung mới.
                    // WriteLine sẽ tự động thêm \r\n SAU nội dung của bạn.
                    sw.Write(lineToAppend);
                }

                Console.WriteLine("Đã thêm dòng (StreamWriter) thành công!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi ghi file: {ex.Message}");
            }
        }

        public void Insert(SinhVien x)
        {
            #region Kiểm tra tính duy nhất của mã sinh viên 
            var lst = SelectAll();
            foreach (var sv in lst)
                if (sv.MaSinhVien == x.MaSinhVien)
                    throw new Exception("Đã tồn tại sinh viên có mã " + x.MaSinhVien);
            #endregion

            #region Thực hiện save
            String noiDung = String.Format("{0},{1},{2},{3},{4},{5}",
                    x.MaSinhVien,
                    x.MaNganhDaoTao,
                    x.HoTen,
                    x.GioiTinhNam ? "Nam" : "Nữ",
                    x.NgaySinh.ToString("dd/MM/yyyy"),
                    x.GhiChu);

            //var fi = new FileInfo(FILE_NAME);
            //if (fi.Length > 20)
            //    File.AppendAllText(FILE_NAME, "\r\n" + noiDung);
            //else
            //    File.AppendAllText(FILE_NAME, noiDung);

            AppendLineConditionally(FILE_NAME, noiDung);
            #endregion
        }

    }
}
