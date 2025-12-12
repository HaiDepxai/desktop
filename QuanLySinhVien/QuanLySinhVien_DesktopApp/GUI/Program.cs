using QuanLySinhVien_DesktopApp.DAO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLySinhVien_DesktopApp
{
    internal static class Program
    {
        private static SinhVienDAO _daoSV = null;

        public static SinhVienDAO daoSV
        {
            get
            {
                if (_daoSV == null)
                {
                    _daoSV = new SinhVienDAO();
                    // _daoSV.SetFileName(@"C:\Users\nvtrung\source\repos\2025-2026\C3\StudentManager\StudentManagerWin\SinhVien.txt");
                    //_daoSV.SetFileName(Application.StartupPath + "\\SinhVien.txt");
                    _daoSV.SetFileName(System.IO.Path.Combine(Application.StartupPath, "SinhVien.txt"));
                
                }

                return _daoSV;
            }
        }

        private static NganhDaoTaoDAO _daoNganh = null;

        public static NganhDaoTaoDAO daoNganh
        {
            get
            {
                if (_daoNganh == null)
                {
                    _daoNganh = new NganhDaoTaoDAO();
                    //_daoNganh.SetFileName(@"C:\Users\nvtrung\source\repos\2025-2026\C3\StudentManager\StudentManagerWin\Nganh.txt");
                    _daoNganh.SetFileName(Application.StartupPath + "\\Nganh.txt");
                }

                return _daoNganh;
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
