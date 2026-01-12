using System;
using System.Collections.Generic;
using QuanLyQuanCafe.DataAccess;
using QuanLyQuanCafe.Models;

namespace QuanLyQuanCafe.BusinessLogic
{
    /// <summary>
    /// BanBLL - Business Logic for Ban (Table) management
    /// Handles business rules for table operations
    /// </summary>
    public class BanBLL
    {
        private BanDAO _banDAO;

        public BanBLL()
        {
            _banDAO = new BanDAO();
        }

        public List<Ban> GetAllBan()
        {
            return _banDAO.GetAllBan();
        }

        public Ban GetBanById(int maBan)
        {
            return _banDAO.GetBanById(maBan);
        }

        public bool AddBan(Ban ban)
        {
            if (string.IsNullOrEmpty(ban.TenBan))
                throw new Exception("Tên bàn không ???c ?? tr?ng");
            
            return _banDAO.AddBan(ban);
        }

        public bool UpdateBan(Ban ban)
        {
            if (ban.MaBan <= 0)
                throw new Exception("Mã bàn không h?p l?");
            
            if (string.IsNullOrEmpty(ban.TenBan))
                throw new Exception("Tên bàn không ???c ?? tr?ng");

            return _banDAO.UpdateBan(ban);
        }

        public bool DeleteBan(int maBan)
        {
            if (maBan <= 0)
                throw new Exception("Mã bàn không h?p l?");

            return _banDAO.DeleteBan(maBan);
        }

        public List<Ban> GetAvailableBan()
        {
            List<Ban> allBan = _banDAO.GetAllBan();
            List<Ban> availableBan = new List<Ban>();
            
            foreach (Ban ban in allBan)
            {
                if (ban.TrangThai == "Tr?ng")
                    availableBan.Add(ban);
            }
            return availableBan;
        }
    }
}
