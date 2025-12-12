using Dapper;
using QuanLySinhVien.DAO.Services;
using QuanLySinhVien.Model;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLySinhVien.DAO
{
    public class NganhDaoTaoDAO : BaseDAO, INganhDaoTaoDAO
    {
        public NganhDaoTaoDAO(String connectionString) : base(connectionString) { }

        public List<NganhDaoTao> SelectAll()
        {
            #region OLD CODE
            //            // 1. Tạo kết nối
            //            var cnn = this.GetConnection();

            //            // 2. Tạo cmd
            //            DbCommand cmd = cnn.CreateCommand();
            //            cmd.CommandText = @"
            //SELECT  MaNganhDaoTao, TenNganhDaoTao
            //FROM    NganhDaoTao";

            //            // 3. Thực cmd Execute reader
            //            var dr = cmd.ExecuteReader();

            //            // 4. Khai thác kq
            //            var lst = new List<NganhDaoTao>();
            //            while (dr.Read())
            //            {
            //                var maNganh = dr.GetString(0);
            //                var tenNganh = dr.GetString(1);
            //                var nganh = new NganhDaoTao(maNganh, tenNganh);
            //                lst.Add(nganh);
            //            }

            //            // 5. Giải phóng tài nguyên
            //            dr.Close();
            //            cnn.Close();

            //            return lst; 
            #endregion

            var cnn = GetConnection();
            var lst = cnn.Query<NganhDaoTao>(@"
SELECT  MaNganhDaoTao AS MaNganh, 
        TenNganhDaoTao AS TenNganh 
FROM NganhDaoTao").ToList();
            return lst;
        }
    }
}
