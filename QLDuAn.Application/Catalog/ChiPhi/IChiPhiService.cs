using QLDuASolution.ViewModels.Catalog.ChiPhis;
using QLDuASolution.ViewModels.Catalog.GiaDoans;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuAnSolution.Application.Catalog.ChiPhi
{
    public interface IChiPhiService
    {
        Task<int> Create(ChiPhiCreateRequest request);
        Task<int> Update(ChiPhiUpdateRequest request);
        Task<int> Delete(int IdChiPhi);
        Task<List<ChiPhiViewModel>> GetAll();

        Task<ChiPhiViewModel> GetById(int IdChiPhi);
        Task<List<ChiPhiViewModel>> GetByIdDuAn(int IdDuAn);
        Task<decimal> GetTongChiPhiByDuAnId(int idDuAn);
        // Phương thức thống kê
        Task<List<ThayDoiChiPhiViewModel>> ThongKeThayDoiChiPhiAsync();
    }
}