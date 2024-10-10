using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;
using QLDuAnSolution.Data.Entities;
using QLDuASolution.ViewModels.Catalog.Common;
using QLDuASolution.ViewModels.Catalog.GiaDoans;
using QLDuASolution.ViewModels.Catalog.TaiKhoan;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text;
using System.Threading.Tasks;

namespace QLDuAnSolution.Application.System.User
{
    public interface IUserService
    {
        Task<int> Create(TaiKhoanCreateService request);
        Task<int> Update(TaiKhoanUpdateService request);
        Task<int> Delete(int IdTaiKhoan);
        Task<List<TaiKhoanViewModel>> GetAll();

        Task<TaiKhoanViewModel> GetById(int IdTaiKhoan);
        
        Task<QLDuASolution.ViewModels.Catalog.Common.PagedResult<TaiKhoanViewModel>> GetUserPaging(TaiKhoanPagingRequest request);
    }
}
