using QLDuASolution.ViewModels.Catalog.BaoCao;
using QLDuASolution.ViewModels.Catalog.GiaDoans;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuAnSolution.Application.Catalog.BaoCao
{
    public interface IBaoCaoService
    {
        Task<int> Create(BaoCaoCreateRequest request);
        Task<int> Update(BaoCaoUpdateRequest request);
        Task<int> Delete(int IdBaoCao,int IdDuAn);
        Task<List<BaoCaoViewModel>> GetAll();

        Task<BaoCaoViewModel> GetById(int IdBaoCao, int IdDuAn);
        Task<int> Update(GiaiDoanUpdateRequest request);
    }
}
