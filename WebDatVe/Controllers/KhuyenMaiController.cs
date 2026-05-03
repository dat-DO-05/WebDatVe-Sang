using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebDatVe.Models;

[ApiController]
[Route("api/[controller]")]
public class KhuyenMaiController : ControllerBase
{
    private readonly AppDbContext _context;

    public KhuyenMaiController(AppDbContext context)
    {
        _context = context;
    }

    // =========================
    // GET ACTIVE
    // =========================
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var now = DateTime.Now;

        var data = await _context.KhuyenMai
            .Where(x =>
                x.trangThai == "HOAT_DONG" &&
                x.thoiGianBatDau <= now &&
                x.thoiGianKetThuc >= now)
            .Select(x => new
            {
                x.idKhuyenMai,
                x.tenKhuyenMai,
                x.moTa,
                x.loaiGiamGia,
                x.giaTriGiam,
                x.thoiGianBatDau,
                x.thoiGianKetThuc,
                x.trangThai
            })
            .ToListAsync();

        return Ok(data);
    }

    // =========================
    // ADMIN GET ALL
    // =========================
    [HttpGet("tatca")]
    public async Task<IActionResult> GetAllAdmin()
    {
        var data = await _context.KhuyenMai.ToListAsync();
        return Ok(data);
    }

    // =========================
    // GET BY ID
    // =========================
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var km = await _context.KhuyenMai
            .Where(x => x.idKhuyenMai == id)
            .FirstOrDefaultAsync();

        if (km == null)
            return NotFound("Không tìm thấy khuyến mãi");

        return Ok(km);
    }

    // =========================
    // CREATE (SAFE VERSION)
    // =========================
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] KhuyenMai model)
    {
        if (model == null)
            return BadRequest("Dữ liệu không hợp lệ");

        if (model.thoiGianBatDau >= model.thoiGianKetThuc)
            return BadRequest("Thời gian khuyến mãi không hợp lệ");

        // check trùng tên
        bool tonTai = await _context.KhuyenMai
            .AnyAsync(x => x.tenKhuyenMai == model.tenKhuyenMai);

        if (tonTai)
            return BadRequest("Khuyến mãi đã tồn tại");

        model.trangThai = "HOAT_DONG";

        _context.KhuyenMai.Add(model);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Tạo khuyến mãi thành công",
            model.idKhuyenMai
        });
    }

    // =========================
    // UPDATE (SAFE)
    // =========================
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] KhuyenMai model)
    {
        var km = await _context.KhuyenMai.FindAsync(id);

        if (km == null)
            return NotFound("Không tìm thấy khuyến mãi");

        km.tenKhuyenMai = model.tenKhuyenMai;
        km.moTa = model.moTa;
        km.loaiGiamGia = model.loaiGiamGia;
        km.giaTriGiam = model.giaTriGiam;
        km.thoiGianBatDau = model.thoiGianBatDau;
        km.thoiGianKetThuc = model.thoiGianKetThuc;
        km.trangThai = model.trangThai;

        await _context.SaveChangesAsync();

        return Ok(km);
    }

    // =========================
    // DELETE (SOFT DELETE)
    // =========================
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var km = await _context.KhuyenMai.FindAsync(id);

        if (km == null)
            return NotFound("Không tìm thấy khuyến mãi");

        km.trangThai = "HUY";

        await _context.SaveChangesAsync();

        return Ok("Hủy khuyến mãi thành công");
    }
}