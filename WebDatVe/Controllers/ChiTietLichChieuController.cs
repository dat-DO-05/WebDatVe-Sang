using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebDatVe.Models;

[ApiController]
[Route("api/[controller]")]
public class ChiTietLichChieuController : ControllerBase
{
    private readonly AppDbContext _context;

    public ChiTietLichChieuController(AppDbContext context)
    {
        _context = context;
    }

    // =========================
    // GET SƠ ĐỒ GHẾ
    // =========================
    [HttpGet]
    public async Task<IActionResult> GetSoDo([FromQuery] int idLichChieu)
    {
        var lc = await _context.LichChieu.FindAsync(idLichChieu);

        if (lc == null)
            return NotFound("Không tìm thấy lịch chiếu");

        var data = await _context.ChiTietLichChieu
            .Include(x => x.ChiTietPhong)
            .Where(x => x.idLichChieu == idLichChieu)
            .OrderBy(x => x.ChiTietPhong.soGhe)
            .Select(x => new
            {
                x.idChiTiet,
                x.idChiTietPhong,
                x.ChiTietPhong.soGhe,
                x.ChiTietPhong.loaiGhe,
                x.ChiTietPhong.heSoGia,
                giaTien = lc.giaCoSo * x.ChiTietPhong.heSoGia,
                x.trangThai,
                x.idNguoiDung,
                x.thoiGianGiu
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
        var ct = await _context.ChiTietLichChieu.FindAsync(id);

        if (ct == null)
            return NotFound("Không tìm thấy ghế");

        return Ok(ct);
    }

    // =========================
    // GIỮ GHẾ (5 phút)
    // =========================
    [HttpPost("giu")]
    public async Task<IActionResult> GiuGhe([FromBody] GiuGheRequest req)
    {
        var ct = await _context.ChiTietLichChieu
            .FirstOrDefaultAsync(x =>
                x.idLichChieu == req.idLichChieu &&
                x.idChiTietPhong == req.idChiTietPhong);

        if (ct == null)
            return NotFound("Không tìm thấy ghế");

        // =========================
        // AUTO RELEASE nếu hết hạn
        // =========================
        if (ct.trangThai == "DANG_DAT" &&
            ct.thoiGianGiu.HasValue &&
            ct.thoiGianGiu.Value.AddMinutes(5) < DateTime.Now)
        {
            ct.trangThai = "TRONG";
            ct.idNguoiDung = null;
            ct.thoiGianGiu = null;
        }

        // =========================
        // CHECK trạng thái
        // =========================
        if (ct.trangThai == "DA_DAT")
            return BadRequest("Ghế đã được đặt");

        if (ct.trangThai == "DANG_DAT" && ct.idNguoiDung != req.idNguoiDung)
            return BadRequest("Ghế đang được người khác giữ");

        // =========================
        // GIỮ GHẾ
        // =========================
        ct.trangThai = "DANG_DAT";
        ct.idNguoiDung = req.idNguoiDung;
        ct.thoiGianGiu = DateTime.Now;

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Giữ ghế thành công (5 phút)",
            ct.idChiTiet
        });
    }

    // =========================
    // THẢ GHẾ
    // =========================
    [HttpPost("tha")]
    public async Task<IActionResult> ThaGhe([FromBody] GiuGheRequest req)
    {
        var ct = await _context.ChiTietLichChieu
            .FirstOrDefaultAsync(x =>
                x.idLichChieu == req.idLichChieu &&
                x.idChiTietPhong == req.idChiTietPhong &&
                x.idNguoiDung == req.idNguoiDung);

        if (ct == null)
            return NotFound("Không tìm thấy ghế");

        if (ct.trangThai == "DA_DAT")
            return BadRequest("Không thể thả ghế đã đặt");

        ct.trangThai = "TRONG";
        ct.idNguoiDung = null;
        ct.thoiGianGiu = null;

        await _context.SaveChangesAsync();

        return Ok("Đã thả ghế");
    }
}

// =========================
// DTO
// =========================
public class GiuGheRequest
{
    public int idLichChieu { get; set; }
    public int idChiTietPhong { get; set; }
    public int idNguoiDung { get; set; }
}