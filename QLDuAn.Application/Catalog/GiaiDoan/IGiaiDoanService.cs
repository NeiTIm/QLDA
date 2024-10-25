using QLDuASolution.ViewModels.Catalog.DuAns;
using QLDuASolution.ViewModels.Catalog.GiaDoans;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuAnSolution.Application.Catalog.GiaiDoan
{
    public interface IGiaiDoanService
    {
        Task<int> Create(GiaiDoanCreateRequest request);
        Task<int> Update(GiaiDoanUpdateRequest request);
        Task <int>Delete(int IdGiaiDoan);
        Task<List<GiaiDoanViewModel>> GetAll();

        Task<GiaiDoanUpdateRequest> GetById(int IdGiaiDoan);
        Task<List<GiaiDoanViewModel>> GetByIdDuAn(int IdDuAn);
        Task<GiaiDoanViewModel> GetByIdGiaiDoan(int IdGiaiDoan);
        Task<int> CalculateProgress(int idGiaiDoan);
    }
}
