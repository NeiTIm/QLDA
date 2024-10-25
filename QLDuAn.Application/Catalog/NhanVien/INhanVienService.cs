using QLDuASolution.ViewModels.Catalog.CongViecs;
using QLDuASolution.ViewModels.Catalog.DuAns;
using QLDuASolution.ViewModels.Catalog.GiaDoans;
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
        Task<int> Update(NhanVienViewModel request);
        Task<int> Delete(int IdNhanVien);
        Task<IEnumerable<NhanVienViewModel>> GetAll();

        Task<IEnumerable<NhanVienViewModel>> GetAllNhanVien(int idTaiKhoan);

        Task<NhanVienViewModel> GetByIdNV(int IdNhanVien);

        Task<NhanVienViewModel> GetById(int IdNhanVien, int TaiKhoan);
        Task<NhanVienViewModel> GetByTaiKhoanId(int idTaiKhoan);
        Task<List<DuAnViewModel>> GetDuAnByIdTaiKhoan(int idTaiKhoan);
        Task<bool> UpdateIdTaiKhoan(int id, int newIdTaiKhoan);

        Task<IEnumerable<NhanVienViewModel>> GetNhanViensWithoutAccount();
        Task<IEnumerable<NhanVienViewModel>> GetAllNhanVienNhom(int idNhom);

        Task<NhanVienViewModel> GetByNhanVienCoTaiKhoan(int idTaiKhoan);

        Task<NhanVienViewModel> GetByIdNhom(int IdNhanVien, int IdNhom);

        Task<List<NhanVienViewModel>> GetIdNVChungNhomChuaCoCongViec(int IdNhanVienLeader, int IdCongViec);

        Task<List<CongViecViewModel>> GetIdCongViecCuaNV(int IdNhanVien, int IdGiaiDoan);

        Task<List<NhomPhatTrienViewModel>> GetByIdNhomPT(int IdNhanVien);
    }
}
