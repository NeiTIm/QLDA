using Microsoft.AspNetCore.Http;
using QLDuASolution.ViewModels.Catalog.Common;
using QLDuASolution.ViewModels.Catalog.TaiKhoan;

namespace QLDuAnSolution.WebAdmin.Services
{
    public interface ITaiKhoanApiClient
    {
        Task<string> Authenticate(TaiKhoanCreateService request);


        Task<PagedResult<TaiKhoanViewModel>> GetTaiKhoanPagings(TaiKhoanPagingRequest request);

    }
}
