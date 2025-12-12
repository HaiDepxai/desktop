using QuanLySinhVien.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLySinhVien.DAO.Services
{
    public interface INganhDaoTaoDAO
    {
        List<NganhDaoTao> SelectAll();
    }
}
