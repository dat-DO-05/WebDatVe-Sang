using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebDatVe.Models;

[ApiController]
[Route("api/[controller]")]
public class ChiTietPhongController : ControllerBase
{
    private readonly AppDbContext _context;

    public ChiTietPhongController(AppDbContext context)
    {
        _context = context;
    }

    // =========================
    // GET ALL
    // =========================
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? idPhong)
    {
        var query = _context.ChiTietPhong.AsQueryable();

        if (idPhong.HasValue)
            query = query.Where(x => x.idPhong == idPhong.Value);

        var data = await query
            .OrderBy(x => x.soGhe)
            .Select(x => new
            {
                x.idChiTietPhong,
                x.idPhong,
                x.soGhe,
                x.loaiGhe,
                x.heSoGia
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
        var ghe = await _context.ChiTietPhong
            .Where(x => x.idChiTietPhong == id)
            .FirstOrDefaultAsync();

        if (ghe == null)
            return NotFound("Không tìm thấy ghế");

        return Ok(ghe);
    }

    // =========================
    // CREATE (SAFE)
    // =========================
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ChiTietPhong model)
    {
        if (model == null)
            return BadRequest("Dữ liệu không hợp lệ");

        // check phòng tồn tại
        var phongTonTai = await _context.Phong.AnyAsync(x => x.idPhong == model.idPhong);
        if (!phongTonTai)
            return BadRequest("Phòng không tồn tại");

        // check trùng ghế
        bool trungGhe = await _context.ChiTietPhong.AnyAsync(x =>
            x.idPhong == model.idPhong &&
            x.soGhe == model.soGhe);

        if (trungGhe)
            return BadRequest("Ghế đã tồn tại trong phòng");

        _context.ChiTietPhong.Add(model);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Tạo ghế thành công",
            model.idChiTietPhong
        });
    }

    // =========================
    // UPDATE (SAFE - KHÔNG ĐỔI PHÒNG)
    // =========================
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] ChiTietPhong model)
    {
        var ghe = await _context.ChiTietPhong.FindAsync(id);

        if (ghe == null)
            return NotFound("Không tìm thấy ghế");

        // CHỈ cho sửa loại ghế + hệ số giá
        ghe.loaiGhe = model.loaiGhe;
        ghe.heSoGia = model.heSoGia;

        await _context.SaveChangesAsync();

        return Ok(ghe);
    }

    // =========================
    // DELETE (SAFE CHECK)
    // =========================
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var ghe = await _context.ChiTietPhong.FindAsync(id);

        if (ghe == null)
            return NotFound("Không tìm thấy ghế");

        // check đang được dùng trong lịch chiếu
        bool dangSuDung = await _context.ChiTietLichChieu
            .AnyAsync(x => x.idChiTietPhong == id);

        if (dangSuDung)
            return BadRequest("Ghế đang được sử dụng, không thể xóa");

        _context.ChiTietPhong.Remove(ghe);
        await _context.SaveChangesAsync();

        return Ok("Xóa thành công");
    }
}