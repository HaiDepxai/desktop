using QuanLySinhVien.DAO;
using QuanLySinhVien.DAO.FakeDAO;
using QuanLySinhVien.DAO.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLySinhVien
{
    internal static class Program
    {
        //private static string CONNECTION_STRING = "Server=localhost;Database=SinhVienDB;Trusted_Connection=True;";
        private static string CONNECTION_STRING = "Server=DESKTOP-FF1278R\\SQLEXPRESS;Database=SinhVienDB;Trusted_Connection=True;";

        private static ISinhVienDAO daoSV = null;
        public static ISinhVienDAO DaoSV
        {
            get
            {
                if (daoSV == null)
                {
                    // đọc file cấu hình -> lấy chuỗi kết nối
                    daoSV = new SinhVienDAO(CONNECTION_STRING);
                }
                return daoSV;
            }
        }

        private static INganhDaoTaoDAO daoNDT = null;
        public static INganhDaoTaoDAO DaoNDT
        {
            get
            {
                if (daoNDT == null)
                {
                    daoNDT = new NganhDaoTaoDAO(CONNECTION_STRING);
                    //daoNDT = new FakeNganhDAO();
                }
                return daoNDT;
            }
        }

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormSinhVien_List());
        }
    }
}
