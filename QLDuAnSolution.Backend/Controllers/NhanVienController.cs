using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLDuAnSolution.Application.Catalog.GiaiDoan;
using QLDuAnSolution.Application.Catalog.NhanVien;
using QLDuAnSolution.Data.EF;
using QLDuASolution.ViewModels.Catalog.CongViecs;
using QLDuASolution.ViewModels.Catalog.DuAns;
using QLDuASolution.ViewModels.Catalog.GiaDoans;
using QLDuASolution.ViewModels.Catalog.NhanVien;
using QLDuASolution.ViewModels.Catalog.NhomPhatTrien;

namespace QLDuAnSolution.Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NhanVienController : ControllerBase
    {
        private readonly INhanVienService _nhanVienService;
        private readonly QLDuAnDBContext _dbContext; // Khai báo DbContext
        public NhanVienController(INhanVienService nhanVienService, QLDuAnDBContext dbContext)
        {
            _nhanVienService = nhanVienService;
            _dbContext = dbContext;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<NhanVienViewModel>>> Get()
        {
            var nhanVienList = await _nhanVienService.GetAll();
            return Ok(nhanVienList);
        }

        //[HttpGet("nhanviens")]
        //public async Task<ActionResult<IEnumerable<NhanVienViewModel>>> GetAllNhanVien()
        //{
        //    var nhanVienList = await _nhanVienService.GetAllNhanVien();
        //    return Ok(nhanVienList);
        //}
        [HttpGet("{IdNhanVien}/nhanviens")]
        public async Task<ActionResult<NhanVienViewModel>> GetByIdNV(int IdNhanVien)

        {
            try
            {
                var nhanvien = await _nhanVienService.GetByIdNV(IdNhanVien);
                if (nhanvien == null)
                    return NotFound($"Cannot find NhanVien with Id {IdNhanVien}");
                return Ok(nhanvien);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving data from the server: {ex.Message}");
            }
        }
        [HttpGet("{IdTaiKhoan}/nhanvien/{IdNhanVien}")]
        public async Task<ActionResult<NhanVienViewModel>> GetById(int IdNhanVien, int TaiKhoan)

        {
            try
            {
                var nhanvien = await _nhanVienService.GetById(IdNhanVien, TaiKhoan);
                if (nhanvien == null)
                    return NotFound($"Cannot find NhanVien with Id {IdNhanVien}");
                return Ok(nhanvien);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving data from the server: {ex.Message}");
            }
        }

        [HttpGet("{IdNhom}/nhanviens/{IdNhanVien}")]
        public async Task<ActionResult<NhanVienViewModel>> GetByIdNhom(int IdNhanVien, int IdNhom)

        {
            try
            {
                var nhanvien = await _nhanVienService.GetById(IdNhanVien, IdNhom);
                if (nhanvien == null)
                    return NotFound($"Cannot find NhanVien with Id {IdNhanVien}");
                return Ok(nhanvien);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving data from the server: {ex.Message}");
            }
        }
        [HttpPut("{id}/update-id-tai-khoan")]
        public async Task<ActionResult> UpdateIdTaiKhoan(int id, [FromBody] int newIdTaiKhoan)
        {
            try
            {
                // Gọi service để cập nhật IdTaiKhoan cho nhân viên
                var result = await _nhanVienService.UpdateIdTaiKhoan(id, newIdTaiKhoan);

                if (!result)
                {
                    return NotFound($"Cannot find NhanVien with Id {id}");
                }

                return NoContent(); // Trả về 204 No Content nếu thành công
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error updating data: {ex.Message}");
            }
        }

        [HttpGet("{IdTaiKhoan}/nhanviencotaikhoan")]
        public async Task<ActionResult<IEnumerable<NhanVienViewModel>>> GetByNhanVienCoTaiKhoan(int IdTaiKhoan)
        {
            try
            {
                var nhanvien = await _nhanVienService.GetByNhanVienCoTaiKhoan(IdTaiKhoan);
                if (nhanvien == null)
                    return NotFound($"Cannot find NhanVien with Id {IdTaiKhoan}");
                return Ok(nhanvien);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving data from the server: {ex.Message}");
            }
        }



        [HttpGet("{IdTaiKhoan}/nhanvien")]
        public async Task<ActionResult<IEnumerable<NhanVienViewModel>>> GetAllNhanVien(int IdTaiKhoan)
        {
            try
            {
                var nhanvien = await _nhanVienService.GetAllNhanVien(IdTaiKhoan);
                if (nhanvien == null)
                    return NotFound($"Cannot find NhanVien with Id {IdTaiKhoan}");
                return Ok(nhanvien);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving data from the server: {ex.Message}");
            }
        }

        [HttpGet("{IdNhom}/nhanvienchuaconhom")]
        public async Task<ActionResult<IEnumerable<NhanVienViewModel>>> GetAllNhanVienNhom(int IdNhom)
        {
            try
            {
                var nhanvien = await _nhanVienService.GetAllNhanVienNhom(IdNhom);
                if (nhanvien == null)
                    return NotFound($"Cannot find NhanVien with Id {IdNhom}");
                return Ok(nhanvien);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving data from the server: {ex.Message}");
            }
        }
        [HttpGet("{IdCongViec}/congviec/{IdLeader}/nhanvien")]
        public async Task<ActionResult<List<NhanVienViewModel>>> GetIdNVChungNhomChuaCoCongViec(int IdCongViec, int IdLeader)
        {
            try
            {
                var nhanvien = await _nhanVienService.GetIdNVChungNhomChuaCoCongViec(IdLeader, IdCongViec);
                if (nhanvien == null || nhanvien.Count == 0)
                    return NotFound($"Cannot find any NhanVien in the same group as leader with Id {IdLeader} who hasn't been assigned to job {IdCongViec}");

                return Ok(nhanvien);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving data from the server: {ex.Message}");
            }
        }
        [HttpGet("{IdNhanVien}/giaidoan/{IdGiaiDoan}/congviec")]
        public async Task<ActionResult<List<CongViecViewModel>>> GetIdCongViecCuaNV(int IdNhanVien, int IdGiaiDoan)
        {
            try
            {
                var nhanvien = await _nhanVienService.GetIdCongViecCuaNV(IdNhanVien, IdGiaiDoan);
                if (nhanvien == null || nhanvien.Count == 0)
                    return NotFound($"Cannot find any NhanVien in the same group as leader with Id {IdNhanVien} who hasn't been assigned to job {IdNhanVien}");

                return Ok(nhanvien);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving data from the server: {ex.Message}");
            }
        }


        [HttpPost]
        public async Task<ActionResult> Create([FromBody] NhanVienCreateRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var IdNhanVien = await _nhanVienService.Create(request);
                if (IdNhanVien == 0)
                    return BadRequest("Creation failed.");

                var giaidoan = await _nhanVienService.GetByIdNV(IdNhanVien);
                return CreatedAtAction(nameof(GetById), new { IdNhanVien = IdNhanVien }, giaidoan);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error creating NhanVien: {ex.Message}");
            }
        }

        [HttpPut("nhanviens/{IdNhanVien}")]
        public async Task<ActionResult> Update([FromBody] NhanVienViewModel request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var affectedResult = await _nhanVienService.Update(request);
                if (affectedResult == 0)
                    return NotFound($"Cannot update NhanVien with Id {request.IdNhanVien}");

                return Ok("Update successful");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error updating Nhanvien: {ex.Message}");
            }
        }

        //[HttpPut("/{IdTaiKhoan}/taikhoans/{IdNhanVien}")]
        //public async Task<ActionResult> UpdateIdTaiKhoan(int IdTaiKhoan, int IdNhanVien, [FromBody] NhanVienViewModel request)
        //{
        //    try
        //    {
        //        // Kiểm tra tính hợp lệ của mô hình
        //        if (!ModelState.IsValid)
        //            return BadRequest(ModelState);

        //        // Thiết lập IdTaiKhoan cho request
        //        request.IdTaiKhoan = IdTaiKhoan; // Gán IdTaiKhoan từ tham số vào model

        //        // Gọi dịch vụ để cập nhật IdTaiKhoan
        //        var affectedResult = await _nhanVienService.UpdateIdTaiKhoan(request);
        //        if (affectedResult == 0)
        //            return NotFound($"Cannot update NhanVien with Id {IdNhanVien}");

        //        return Ok("Update successful");
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(StatusCodes.Status500InternalServerError, $"Error updating Nhanvien: {ex.Message}");
        //    }
        //}

        [HttpDelete ("delete/{IdNhanVien}")]
        public async Task<ActionResult> Delete(int IdNhanVien)
        {
            try
            {
                var affectedResult = await _nhanVienService.Delete(IdNhanVien);
                if (affectedResult == 0)
                    return NotFound($"Cannot delete NhanVien with Id {IdNhanVien}");

                return Ok("Delete successful");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error deleting NhanVien: {ex.Message}");
            }
        }

        [HttpGet("{IdTaiKhoan}/duans")]
        public async Task<ActionResult<List<DuAnViewModel>>> GetDuAnByIdTaiKhoan(int IdTaiKhoan)
        
            {
            try
            {
                // Gọi dịch vụ để lấy danh sách dự án theo IdTaiKhoan
                var duAnList = await _nhanVienService.GetDuAnByIdTaiKhoan(IdTaiKhoan);

                if (duAnList == null || !duAnList.Any())
                    return NotFound($"Cannot find any DuAn for IdTaiKhoan {IdTaiKhoan}");

                return Ok(duAnList);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving data from the server: {ex.Message}");
            }
        }

        [HttpPost("{IdTaiKhoan}/nhanviens/assign/{idNhanVien}")]
        public async Task<ActionResult> AssignTaiKhoanToNhanVien(int IdTaiKhoan, int idNhanVien)
        {
            try
            {
                // Cập nhật IdTaiKhoan cho nhân viên được chọn
                var result = await _nhanVienService.UpdateIdTaiKhoan(idNhanVien, IdTaiKhoan);
                if (!result)
                {
                    return BadRequest($"Không thể cập nhật IdTaiKhoan cho nhân viên có Id {idNhanVien}.");
                }

                return Ok("Cập nhật IdTaiKhoan cho nhân viên thành công.");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Có lỗi xảy ra: {ex.Message}");
            }
        }
        [HttpGet("{IdNhanVien}/nhomthuocnhanvien")]
        public async Task<ActionResult<List<NhomPhatTrienViewModel>>> GetByIdNhomPT(int IdNhanVien)
        {
            try
            {
                var nhomPhatTrien = await _nhanVienService.GetByIdNhomPT(IdNhanVien);

                // Kiểm tra xem danh sách có rỗng không
                if (nhomPhatTrien == null || !nhomPhatTrien.Any())
                    return NotFound($"Không tìm thấy nhóm phát triển cho nhân viên với Id {IdNhanVien}");

                return Ok(nhomPhatTrien);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Lỗi khi lấy dữ liệu từ máy chủ: {ex.Message}");
            }
        }


    }
}
