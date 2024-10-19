using QLDuASolution.ViewModels.Catalog.CongViecs;
using QLDuASolution.ViewModels.Catalog.PhanCongCongViec;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuAnSolution.Application.Catalog.PhanCongCongViec
{
    public interface IPhanCongCongViecService
    {
        Task Create(PhanCongCongViecCreateRequest request);
        Task<int> Update(PhanCongCongViecUpdateRequest request);
        Task<int> Delete(int Id);
        Task<List<PhanCongCongViecViewModel>> GetAll();

        Task<List<PhanCongCongViecViewModel>> GetByIdPhanCongCongViec(int IdCongViec);
      }
}
