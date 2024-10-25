using QLDuASolution.ViewModels.Catalog.BaoCao;
using QLDuASolution.ViewModels.Catalog.BaoCaoTienDo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuAnSolution.Application.Catalog.BaoCaoTienDo
{
    public interface IBaoCaoTienDoService
    {
        Task<List<BaoCaoTienDoViewModel>> GetAll();
        Task<BaoCaoTienDoViewModel> Get(int IdBaoCaoTienDo);
        Task<List<BaoCaoTienDoViewModel>> GetById(int IdDuAn);
        Task<List<BaoCaoTienDoViewModel>> GetBaoCaoTienDoByIdDuAn(int IdDuAn);
        Task<List<BaoCaoTienDoViewModel>> GetBaoCaoTienDoByIdThanhVien(int IdThanhVien);
        Task<List<BaoCaoTienDoViewModel>> GetBaoCaoTienDoByIdCongViec(int IdCongViec, int IdThanhVien);
        Task<List<BaoCaoTienDoViewModel>> GetBaoCaoTienDo(int IdCongViec);

        Task<int> Create(BaoCaoTienDoCreateRequest request);
        Task<bool> Update(BaoCaoTienDoUpdateRequest request, int IdBaoCao);
        Task Delete(int IdBaoCao);
    }
}