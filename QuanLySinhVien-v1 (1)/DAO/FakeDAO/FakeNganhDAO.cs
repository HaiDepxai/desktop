using QuanLySinhVien.DAO.Services;
using QuanLySinhVien.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLySinhVien.DAO.FakeDAO
{
    public class FakeNganhDAO : INganhDaoTaoDAO
    {
        public List<NganhDaoTao> SelectAll()
        {
            var lst = new List<NganhDaoTao>();
            lst.Add(new NganhDaoTao("N1", "Ngành thứ nhất"));
            lst.Add(new NganhDaoTao("N2", "Ngành thứ hai"));
            lst.Add(new NganhDaoTao("N5", "Ngành thứ ba"));
            lst.Add(new NganhDaoTao("N3", "Ngành thứ bốn"));
            lst.Add(new NganhDaoTao("N4", "Ngành thứ năm"));

            return lst;
        }
    }
}
