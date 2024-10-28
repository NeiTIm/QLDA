
using Microsoft.AspNetCore.Http;
using QLDuAnSolution.Application.Catalog.DuAnImg;
using QLDuAnSolution.Data.Entities;
using QLDuASolution.ViewModels.Catalog.CongViecs;
using QLDuASolution.ViewModels.Catalog.DuAns;
using QLDuASolution.ViewModels.Catalog.GiaDoans;
using QLDuASolution.ViewModels.Catalog.NhomPhatTrien;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text;
using System.Threading.Tasks;
using DuAnImageViewModel = QLDuASolution.ViewModels.Catalog.DuAns.DuAnImageViewModel;

namespace QLDuAnSolution.Application.Catalog.DuAns
{
    public interface IManageDuAnService
    {
        //tra ve id du an
        Task<int> Create (DuAnCreateRequest request);

        Task<int> Update(DuAnUpdateRequest request);

        Task<int> Delete(int IdDuAn);

        Task<DuAnUpdateRequest> GetById(int IdDuAn);

      Task < List<DuAnViewModel>> GetAll();

       Task<PagedResult<DuAnViewModel>> GetAllPaging(GetManageDuAnPagingRequest request);
        Task<int> AddImages(int IduAn, DuAnImgCreateRequest request);
        Task<DuAnImageViewModel> GetImageById(int IdDuAn, int idImage);

        Task<int> RemoveImages( int IdImage);
      

        Task<int> UpdateImages( int IdImage,DuAnImgUpDateRequest request);
        Task<List<DuAnImageViewModel>>GetDuAnImages(int IdDuAn);
        Task GetById(int v, object idDuAn);
        Task<int> AddImages(int IdDuAn, List<IFormFile> files);

        Task<List<GiaiDoanViewModel>> GetGiaiDoan(int IdDuAn);

        Task<List<NhomPhatTrienViewModel>> GetNhomPhatTrien(int IdDuAn);

        Task<double> CalculateProjectProgress(int IdDuAn);
    }
}
