using QLDuASolution.ViewModels.Catalog.Common;
using QLDuASolution.ViewModels.Catalog.DuAns;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QLDuAnSolution.Application.Catalog.DuAns
{
    public interface IPublicDuAnService
    {
        Task<List<DuAnViewModel>> GetAll();
        Task<PagedResult<DuAnViewModel>> GetAllByIdDuAn(GetPublicDuAnPagingRequest request);
    }
}
