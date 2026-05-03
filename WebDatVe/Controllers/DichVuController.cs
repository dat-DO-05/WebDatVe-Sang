using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebDatVe.Models;

[ApiController]
[Route("api/[controller]")]
public class DichVuController : ControllerBase
{
    private readonly AppDbContext _context;

    public DichVuController(AppDbContext context)
    {
        _context = context;
    }

    // =========================
    // GET ALL
    // =========================
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? loai)
    {
        var query = _context.DichVu.AsQueryable();

        if (!string.IsNullOrEmpty(loai))
            query = query.Where(x => x.loaiDichVu == loai);

        var data = await query
            .Select(x => new
            {
                x.idDichVu,
                x.tenDichVu,
                x.loaiDichVu,
                x.giaTien,
                x.moTa,
                x.hinhAnh,
                x.trangThai
            })
            .ToListAsync();

        return Ok(data);
    }

    // =========================
    // GET BY ID
    // =========================
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var dv = await _context.DichVu
            .Where(x => x.idDichVu == id)
            .FirstOrDefaultAsync();

        if (dv == null)
            return NotFound("Không tìm thấy dịch vụ");

        return Ok(dv);
    }

    // =========================
    // CREATE (SAFE)
    // =========================
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] DichVu model)
    {
        if (model == null)
            return BadRequest("Dữ liệu không hợp lệ");

        if (string.IsNullOrEmpty(model.tenDichVu))
            return BadRequest("Thiếu tên dịch vụ");

        if (model.giaTien <= 0)
            return BadRequest("Giá dịch vụ không hợp lệ");

        model.trangThai = "HOAT_DONG";

        _context.DichVu.Add(model);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Tạo dịch vụ thành công",
            model.idDichVu
        });
    }

    // =========================
    // UPDATE (SAFE)
    // =========================
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] DichVu model)
    {
        var dv = await _context.DichVu.FindAsync(id);

        if (dv == null)
            return NotFound("Không tìm thấy dịch vụ");

        dv.tenDichVu = model.tenDichVu;
        dv.loaiDichVu = model.loaiDichVu;
        dv.giaTien = model.giaTien;
        dv.moTa = model.moTa;
        dv.hinhAnh = model.hinhAnh;
        dv.trangThai = model.trangThai;

        await _context.SaveChangesAsync();

        return Ok(dv);
    }

    // =========================
    // DELETE (SAFE CHECK)
    // =========================
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var dv = await _context.DichVu.FindAsync(id);

        if (dv == null)
            return NotFound("Không tìm thấy dịch vụ");

        // check đã dùng trong hóa đơn chưa
        bool dangSuDung = await _context.ChiTietHoaDon
            .AnyAsync(x => x.idDichVu == id);

        if (dangSuDung)
            return BadRequest("Dịch vụ đã được sử dụng, không thể xóa");

        _context.DichVu.Remove(dv);
        await _context.SaveChangesAsync();

        return Ok("Xóa thành công");
    }
}