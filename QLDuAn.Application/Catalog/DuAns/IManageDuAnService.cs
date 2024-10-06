    
using Microsoft.AspNetCore.Http;
using QLDuASolution.ViewModels.Catalog.DuAns;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text;
using System.Threading.Tasks;

namespace QLDuAnSolution.Application.Catalog.DuAns
{
    public interface IManageDuAnService
    {
        //tra ve id du an
        Task<int> Create (DuAnCreateRequest request);

        Task<int> Update(DuAnUpdateRequest request);

        Task<int> Delete(int IdDuAn);


      Task < List<DuAnViewModel>> GetAll();

       Task<PagedResult<DuAnViewModel>> GetAllPaging(GetManageDuAnPagingRequest request);
        Task<int> AddImages(int IduAn, List<IFormFile> files);
        Task<int> RemoveImages(int IdImage);
        Task<int> UpdateImages(int IdImage);
        Task<List<DuAnImageViewModel>>GetDuAnImages(int IdDuAn);
    }
}
