using System;
using System.Collections.Generic;
using QuanLyQuanCafe.DataAccess;
using QuanLyQuanCafe.Models;

namespace QuanLyQuanCafe.BusinessLogic
{
    /// <summary>
    /// DoUongBLL - Business Logic for DoUong (Drink) management
    /// Handles business rules for drink operations
    /// </summary>
    public class DoUongBLL
    {
        private DoUongDAO _doUongDAO;

        public DoUongBLL()
        {
            _doUongDAO = new DoUongDAO();
        }

        public List<DoUong> GetAllDoUong()
        {
            return _doUongDAO.GetAllDoUong();
        }

        public List<DoUong> GetDoUongByCategory(int maDM)
        {
            return _doUongDAO.GetDoUongByCategory(maDM);
        }

        public DoUong GetDoUongById(int maDoUong)
        {
            return _doUongDAO.GetDoUongById(maDoUong);
        }

        public bool AddDoUong(DoUong doUong)
        {
            if (string.IsNullOrEmpty(doUong.TenDoUong))
                throw new Exception("Tên ?? u?ng không ???c ?? tr?ng");

            if (doUong.DonGia <= 0)
                throw new Exception("??n giá ph?i l?n h?n 0");

            if (doUong.MaDM <= 0)
                throw new Exception("Danh m?c không h?p l?");

            return _doUongDAO.AddDoUong(doUong);
        }

        public bool UpdateDoUong(DoUong doUong)
        {
            if (doUong.MaDoUong <= 0)
                throw new Exception("Mã ?? u?ng không h?p l?");

            if (string.IsNullOrEmpty(doUong.TenDoUong))
                throw new Exception("Tên ?? u?ng không ???c ?? tr?ng");

            if (doUong.DonGia <= 0)
                throw new Exception("??n giá ph?i l?n h?n 0");

            if (doUong.MaDM <= 0)
                throw new Exception("Danh m?c không h?p l?");

            return _doUongDAO.UpdateDoUong(doUong);
        }

        public bool DeleteDoUong(int maDoUong)
        {
            if (maDoUong <= 0)
                throw new Exception("Mã ?? u?ng không h?p l?");

            return _doUongDAO.DeleteDoUong(maDoUong);
        }
    }
}
