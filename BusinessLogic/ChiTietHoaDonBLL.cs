using System;
using System.Collections.Generic;
using QuanLyQuanCafe.DataAccess;
using QuanLyQuanCafe.Models;

namespace QuanLyQuanCafe.BusinessLogic
{
    /// <summary>
    /// ChiTietHoaDonBLL - Business Logic for ChiTietHoaDon (Invoice Detail) management
    /// </summary>
    public class ChiTietHoaDonBLL
    {
        private ChiTietHoaDonDAO _chiTietDAO;

        public ChiTietHoaDonBLL()
        {
            _chiTietDAO = new ChiTietHoaDonDAO();
        }

        public List<ChiTietHoaDon> GetChiTietByHoaDon(int maHD)
        {
            return _chiTietDAO.GetChiTietByHoaDon(maHD);
        }

        public bool AddChiTietHoaDon(ChiTietHoaDon chiTiet)
        {
            if (chiTiet.MaHD <= 0)
                throw new Exception("Mã hóa ??n không h?p l?");

            if (chiTiet.MaDoUong <= 0)
                throw new Exception("Mã ?? u?ng không h?p l?");

            if (chiTiet.SoLuong <= 0)
                throw new Exception("S? l??ng ph?i l?n h?n 0");

            if (chiTiet.ThanhTien < 0)
                throw new Exception("Thành ti?n không h?p l?");

            return _chiTietDAO.AddChiTietHoaDon(chiTiet);
        }

        public bool UpdateChiTietHoaDon(ChiTietHoaDon chiTiet)
        {
            if (chiTiet.MaHD <= 0)
                throw new Exception("Mã hóa ??n không h?p l?");

            if (chiTiet.MaDoUong <= 0)
                throw new Exception("Mã ?? u?ng không h?p l?");

            if (chiTiet.SoLuong <= 0)
                throw new Exception("S? l??ng ph?i l?n h?n 0");

            return _chiTietDAO.UpdateChiTietHoaDon(chiTiet);
        }

        public bool DeleteChiTietHoaDon(int maHD, int maDoUong)
        {
            if (maHD <= 0 || maDoUong <= 0)
                throw new Exception("D? li?u không h?p l?");

            return _chiTietDAO.DeleteChiTietHoaDon(maHD, maDoUong);
        }
    }
}
