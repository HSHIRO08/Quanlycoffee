using System;
using System.Collections.Generic;
using QuanLyQuanCafe.DataAccess;
using QuanLyQuanCafe.Models;

namespace QuanLyQuanCafe.BusinessLogic
{
    /// <summary>
    /// HoaDonBLL - Business Logic for HoaDon (Invoice) management
    /// Handles business rules for invoice operations and payment
    /// </summary>
    public class HoaDonBLL
    {
        private HoaDonDAO _hoaDonDAO;
        private ChiTietHoaDonDAO _chiTietDAO;
        private DoUongDAO _doUongDAO;

        public HoaDonBLL()
        {
            _hoaDonDAO = new HoaDonDAO();
            _chiTietDAO = new ChiTietHoaDonDAO();
            _doUongDAO = new DoUongDAO();
        }

        public List<HoaDon> GetAllHoaDon()
        {
            return _hoaDonDAO.GetAllHoaDon();
        }

        public HoaDon GetHoaDonById(int maHD)
        {
            return _hoaDonDAO.GetHoaDonById(maHD);
        }

        public int CreateHoaDon(int maBan)
        {
            if (maBan <= 0)
                throw new Exception("Mã bàn không h?p l?");

            HoaDon hoaDon = new HoaDon
            {
                MaBan = maBan,
                NgayLap = DateTime.Now,
                TrangThaiThanhToan = "Ch?a thanh toán"
            };

            return _hoaDonDAO.AddHoaDon(hoaDon);
        }

        public bool UpdateHoaDon(HoaDon hoaDon)
        {
            if (hoaDon.MaHD <= 0)
                throw new Exception("Mã hóa ??n không h?p l?");

            return _hoaDonDAO.UpdateHoaDon(hoaDon);
        }

        public bool PaymentHoaDon(int maHD)
        {
            HoaDon hoaDon = GetHoaDonById(maHD);
            if (hoaDon == null)
                throw new Exception("Hóa ??n không t?n t?i");

            hoaDon.TrangThaiThanhToan = "?ã thanh toán";
            return UpdateHoaDon(hoaDon);
        }

        public bool DeleteHoaDon(int maHD)
        {
            if (maHD <= 0)
                throw new Exception("Mã hóa ??n không h?p l?");

            _chiTietDAO.DeleteChiTietByHoaDon(maHD);
            return _hoaDonDAO.DeleteHoaDon(maHD);
        }

        public decimal GetTotalAmount(int maHD)
        {
            List<ChiTietHoaDon> details = _chiTietDAO.GetChiTietByHoaDon(maHD);
            decimal total = 0;

            foreach (ChiTietHoaDon detail in details)
            {
                total += detail.ThanhTien;
            }

            return total;
        }

        public bool AddOrderItem(int maHD, int maDoUong, int soLuong)
        {
            if (maHD <= 0)
                throw new Exception("Mã hóa ??n không h?p l?");

            if (soLuong <= 0)
                throw new Exception("S? l??ng ph?i l?n h?n 0");

            DoUong doUong = _doUongDAO.GetDoUongById(maDoUong);
            if (doUong == null)
                throw new Exception("?? u?ng không t?n t?i");

            decimal thanhTien = doUong.DonGia * soLuong;

            ChiTietHoaDon chiTiet = new ChiTietHoaDon(maHD, maDoUong, soLuong, thanhTien);
            return _chiTietDAO.AddChiTietHoaDon(chiTiet);
        }
    }
}
