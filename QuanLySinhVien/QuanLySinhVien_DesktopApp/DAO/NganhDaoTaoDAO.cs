using QuanLySinhVien_DesktopApp.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLySinhVien_DesktopApp.DAO
{
    public class NganhDaoTaoDAO
    {
        //private static string FILE_NAME = "C:\\Users\\nvtrung\\source\\repos\\2025-2026\\C3\\StudentManager\\StudentManagerWin\\Nganh.txt";
        private string FILE_NAME = "C:\\Users\\nvtrung\\source\\repos\\2025-2026\\C3\\StudentManager\\StudentManagerWin\\Nganh.txt";
        
        public void SetFileName(String fileName)
        {
            FILE_NAME = fileName;
        }

        public List<NganhDaoTao> SelectAll()
        {
            var lst = new List<NganhDaoTao>();

            StreamReader sr = new StreamReader(FILE_NAME);

            while (true)
            {
                var line = sr.ReadLine();
                if (line == null)
                    break;

                var info = line.Split(',');

                // Mã ngành đào tạo, Tên ngành
                String maNganh = info[0];
                String tenNganh = info[1];
                var nganh = new NganhDaoTao
                {
                    MaNganhDaoTao = maNganh,
                    TenNganhDaoTao = tenNganh,
                };

                lst.Add(nganh);
            }

            sr.Close();

            return lst;
        }
    }
}
