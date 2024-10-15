using QLDuASolution.ViewModels.Catalog.NhanVien;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuASolution.ViewModels.Catalog.TaiKhoan
{
    public enum PhanQuyenEnum
    {
        QuanLy = 1,
        Leader = 2,
        ThanhVien = 3
    }
    public class TaiKhoanViewModel
    {
        public int IdTaiKhoan { get; set; }
     
        public string Email { get; set; }
        public string MatKhau { get; set; }
        public int PhanQuyen { get; set; }
        public int SelectedNhanVienId { get; set; }
        public List<NhanVienViewModel> NhanViens { get; set; } // Danh sách nhân viên
        public bool HasEmployees { get; set; } // Thêm thuộc tính này

    }
}
