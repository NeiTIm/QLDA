using QLDuASolution.ViewModels.Catalog.GiaDoans;
using QLDuASolution.ViewModels.Catalog.NhanVien;
using QLDuASolution.ViewModels.Catalog.NhomPhatTrien;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuAnSolution.Application.Catalog.NhomPhatTrien
{
    public interface INhomPhatTrienService
    {

        Task<int> Create(NhomPhatTrienCreateRequest request);
        Task<int> Update(NhomPhatTrienUpdateRequest request);
        Task<int> Delete(int IdNhomPhatTrien);
        Task<List<NhomPhatTrienViewModel>> GetAll();
        Task<List<NhomPhatTrienViewModel>> GetByIdDuAn(int IdDuAn);
        Task<NhomPhatTrienViewModel> GetById(int IdNhomPhatTrien);

        Task<List<NhanVienViewModel>> GetByIdNhom(int IdNhom);
    }
}
