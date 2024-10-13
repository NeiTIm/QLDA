using QLDuASolution.ViewModels.Catalog.DuAns;
﻿using QLDuASolution.ViewModels.Catalog.GiaDoans;
using QLDuASolution.ViewModels.Catalog.NhanVien;
using QLDuASolution.ViewModels.Catalog.NhomPhatTrien;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuAnSolution.Application.Catalog.NhanVien
{
    public interface INhanVienService
    {
        Task<int> Create(NhanVienCreateRequest request);
        Task<int> Update(NhanVienUpdateRequest request);
        Task<int> Delete(int IdNhanVien);
        Task<List<NhanVienViewModel>> GetAll();

        Task<NhanVienViewModel> GetById(int IdNhanVien);
        Task<NhanVienViewModel> GetByTaiKhoanId(int idTaiKhoan);
        Task<List<DuAnViewModel>> GetDuAnByIdTaiKhoan(int idTaiKhoan);
    }
}
