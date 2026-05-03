using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebDatVe.Models;

[ApiController]
[Route("api/[controller]")]
public class VeController : ControllerBase
{
    private readonly AppDbContext _context;

    public VeController(AppDbContext context)
    {
        _context = context;
    }

    // =========================
    // GET ALL (lọc theo lịch chiếu)
    // =========================
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? idLichChieu)
    {
        var query = _context.Ve.AsQueryable();

        if (idLichChieu.HasValue)
            query = query.Where(x => x.idLichChieu == idLichChieu.Value);

        var data = await query
            .Select(x => new
            {
                x.idVe,
                x.idLichChieu,
                x.idChiTietPhong,
                x.giaTien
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
        var ve = await _context.Ve
            .Where(x => x.idVe == id)
            .Select(x => new
            {
                x.idVe,
                x.idLichChieu,
                x.idChiTietPhong,
                x.giaTien
            })
            .FirstOrDefaultAsync();

        if (ve == null)
            return NotFound("Không tìm thấy vé");

        return Ok(ve);
    }

    // =========================
    // TẠO VÉ (QUAN TRỌNG)
    // =========================
    [HttpPost("tao")]
    public async Task<IActionResult> TaoVe([FromBody] TaoVeRequest req)
    {
        // check lịch chiếu
        var lc = await _context.LichChieu.FindAsync(req.idLichChieu);
        if (lc == null)
            return NotFound("Không tìm thấy lịch chiếu");

        // check ghế tồn tại
        var ghe = await _context.ChiTietPhong.FindAsync(req.idChiTietPhong);
        if (ghe == null)
            return NotFound("Không tìm thấy ghế");

        // check đã tồn tại vé chưa (tránh bán trùng)
        bool daCoVe = await _context.Ve.AnyAsync(x =>
            x.idLichChieu == req.idLichChieu &&
            x.idChiTietPhong == req.idChiTietPhong);

        if (daCoVe)
            return BadRequest("Ghế này đã có vé");

        // check trạng thái ghế
        var trangThaiGhe = await _context.ChiTietLichChieu
            .FirstOrDefaultAsync(x =>
                x.idLichChieu == req.idLichChieu &&
                x.idChiTietPhong == req.idChiTietPhong);

        if (trangThaiGhe == null)
            return BadRequest("Không tìm thấy trạng thái ghế");

        if (trangThaiGhe.trangThai != "DANG_DAT")
            return BadRequest("Ghế chưa được giữ để thanh toán");

        // tạo vé
        var ve = new Ve
        {
            idLichChieu = req.idLichChieu,
            idChiTietPhong = req.idChiTietPhong,
            giaTien = req.giaTien
        };

        _context.Ve.Add(ve);

        // cập nhật trạng thái ghế -> đã đặt
        trangThaiGhe.trangThai = "DA_DAT";
        trangThaiGhe.thoiGianGiu = null;

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Đặt vé thành công",
            ve.idVe
        });
    }
}

// =========================
// DTO
// =========================
public class TaoVeRequest
{
    public int idLichChieu { get; set; }
    public int idChiTietPhong { get; set; }
    public decimal giaTien { get; set; }
}