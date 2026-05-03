using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebDatVe.Models;

[ApiController]
[Route("api/[controller]")]
public class PhimController : ControllerBase
{
    private readonly AppDbContext _context;

    public PhimController(AppDbContext context)
    {
        _context = context;
    }

    // =========================
    // GET ALL (tối ưu cho UI)
    // =========================
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _context.Phim
            .Select(x => new
            {
                x.idPhim,
                x.tenPhim,
                x.daoDien,
                x.moTa,
                x.dienVien,
                x.loaiPhim,
                x.thoiLuong,
                x.hinhAnh,
                x.trailer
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
        var phim = await _context.Phim
            .Where(x => x.idPhim == id)
            .Select(x => new
            {
                x.idPhim,
                x.tenPhim,
                x.daoDien,
                x.moTa,
                x.dienVien,
                x.loaiPhim,
                x.thoiLuong,
                x.hinhAnh,
                x.trailer
            })
            .FirstOrDefaultAsync();

        if (phim == null)
            return NotFound("Không tìm thấy phim");

        return Ok(phim);
    }

    // =========================
    // CREATE
    // =========================
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Phim model)
    {
        if (model == null)
            return BadRequest("Dữ liệu không hợp lệ");

        if (string.IsNullOrEmpty(model.tenPhim))
            return BadRequest("Tên phim không được trống");

        _context.Phim.Add(model);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Thêm phim thành công",
            model.idPhim
        });
    }

    // =========================
    // UPDATE (SAFE VERSION)
    // =========================
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Phim model)
    {
        var phim = await _context.Phim.FindAsync(id);

        if (phim == null)
            return NotFound("Không tìm thấy phim");

        phim.tenPhim = model.tenPhim;
        phim.daoDien = model.daoDien;
        phim.moTa = model.moTa;
        phim.dienVien = model.dienVien;
        phim.loaiPhim = model.loaiPhim;
        phim.thoiLuong = model.thoiLuong;
        phim.hinhAnh = model.hinhAnh;
        phim.trailer = model.trailer;

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Cập nhật phim thành công",
            phim.idPhim
        });
    }

    // =========================
    // DELETE
    // =========================
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var phim = await _context.Phim.FindAsync(id);

        if (phim == null)
            return NotFound("Không tìm thấy phim");

        _context.Phim.Remove(phim);
        await _context.SaveChangesAsync();

        return Ok("Xóa phim thành công");
    }
}