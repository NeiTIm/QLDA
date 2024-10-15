using QLDuASolution.ViewModels.Catalog.CongViecs;
using QLDuASolution.ViewModels.Catalog.GiaDoans;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuAnSolution.Application.Catalog.CongViec
{
    public interface ICongViecService
    {
        Task<int>Create(CongViecCreateRequest request);
        Task<int> Update(CongViecUpdateRequest request);
        Task<int> Delete(int IdCongViec);
        Task<List<CongViecViewModel>> GetAll();

        Task<CongViecViewModel> GetById(int IdCongViec);

        Task<CongViecViewModel> GetByIdCongViec(int IdCongViec);
        Task<List<CongViecViewModel>> GetByIdGiaiDoan(int IdGiaiDoan);

        Task<List<CongViecViewModel>> GetByIdNhanVien(int IdNhanVien);
    }
}
