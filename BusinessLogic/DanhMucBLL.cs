using System;
using System.Collections.Generic;
using QuanLyQuanCafe.DataAccess;
using QuanLyQuanCafe.Models;

namespace QuanLyQuanCafe.BusinessLogic
{
    /// <summary>
    /// DanhMucBLL - Business Logic for DanhMuc (Category) management
    /// </summary>
    public class DanhMucBLL
    {
        private DanhMucDAO _danhMucDAO;

        public DanhMucBLL()
        {
            _danhMucDAO = new DanhMucDAO();
        }

        public List<DanhMuc> GetAllDanhMuc()
        {
            return _danhMucDAO.GetAllDanhMuc();
        }

        public DanhMuc GetDanhMucById(int maDM)
        {
            return _danhMucDAO.GetDanhMucById(maDM);
        }

        public bool AddDanhMuc(DanhMuc danhMuc)
        {
            if (string.IsNullOrEmpty(danhMuc.TenDM))
                throw new Exception("Tên danh m?c không ???c ?? tr?ng");

            return _danhMucDAO.AddDanhMuc(danhMuc);
        }

        public bool UpdateDanhMuc(DanhMuc danhMuc)
        {
            if (danhMuc.MaDM <= 0)
                throw new Exception("Mã danh m?c không h?p l?");

            if (string.IsNullOrEmpty(danhMuc.TenDM))
                throw new Exception("Tên danh m?c không ???c ?? tr?ng");

            return _danhMucDAO.UpdateDanhMuc(danhMuc);
        }

        public bool DeleteDanhMuc(int maDM)
        {
            if (maDM <= 0)
                throw new Exception("Mã danh m?c không h?p l?");

            return _danhMucDAO.DeleteDanhMuc(maDM);
        }
    }
}
