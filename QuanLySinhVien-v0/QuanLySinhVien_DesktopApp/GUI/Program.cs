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
                    //  _daoSV.SetFileName(@"D:\\c#\\QuanLySinhVien-v0\\QuanLySinhVien_DesktopApp\\SinhVien.txt");
                    _daoSV.SetFileName(Application.StartupPath + "\\SinhVien.txt");
                }
                return _daoSV;
            }
        }
        private static NganhDaoTaoDAO _daoNganh = null;
        public static NganhDaoTaoDAO daoNganh
        {
            get
            {
                if( _daoNganh == null)
                {
                    _daoNganh = new NganhDaoTaoDAO();
                    //_daoNganh.setFileName(@"D:\\c#\\QuanLySinhVien-v0\\QuanLySinhVien_DesktopApp\\SinhVien.txt");
                    _daoNganh.setFileName(Application.StartupPath + "\\Nganh.txt"); 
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
