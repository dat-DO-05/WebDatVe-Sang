using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebDatVe.Models;

[ApiController]
[Route("api/[controller]")]
public class LichChieuController : ControllerBase
{
    private readonly AppDbContext _context;

    public LichChieuController(AppDbContext context)
    {
        _context = context;
    }

    // =========================
    // GET ALL (lọc theo phim)
    // =========================
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? idPhim)
    {
        var query = _context.LichChieu.AsQueryable();

        if (idPhim.HasValue)
            query = query.Where(x => x.idPhim == idPhim.Value);

        var data = await query
            .OrderBy(x => x.thoiGianBatDau)
            .Select(x => new
            {
                x.idLichChieu,
                x.idPhim,
                x.idPhong,
                x.thoiGianBatDau,
                x.thoiGianKetThuc,
                x.giaCoSo,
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
        var lc = await _context.LichChieu
            .Where(x => x.idLichChieu == id)
            .Select(x => new
            {
                x.idLichChieu,
                x.idPhim,
                x.idPhong,
                x.thoiGianBatDau,
                x.thoiGianKetThuc,
                x.giaCoSo,
                x.trangThai
            })
            .FirstOrDefaultAsync();

        if (lc == null)
            return NotFound("Không tìm thấy lịch chiếu");

        return Ok(lc);
    }

    // =========================
    // CREATE (QUAN TRỌNG NHẤT)
    // =========================
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] LichChieu model)
    {
        if (model == null)
            return BadRequest("Dữ liệu không hợp lệ");

        if (model.thoiGianBatDau >= model.thoiGianKetThuc)
            return BadRequest("Thời gian không hợp lệ");

        // check phim + phòng tồn tại
        var phimTonTai = await _context.Phim.AnyAsync(x => x.idPhim == model.idPhim);
        var phongTonTai = await _context.Phong.AnyAsync(x => x.idPhong == model.idPhong);

        if (!phimTonTai || !phongTonTai)
            return BadRequest("Phim hoặc phòng không tồn tại");

        // check trùng lịch
        bool trungLich = await _context.LichChieu.AnyAsync(x =>
            x.idPhong == model.idPhong &&
            x.trangThai == "HOAT_DONG" &&
            x.thoiGianBatDau < model.thoiGianKetThuc &&
            x.thoiGianKetThuc > model.thoiGianBatDau);

        if (trungLich)
            return BadRequest("Phòng đã có lịch chiếu trong khung giờ này");

        model.trangThai = "HOAT_DONG";

        _context.LichChieu.Add(model);
        await _context.SaveChangesAsync();

        // =========================
        // AUTO CREATE SEATS (IMPORTANT)
        // =========================
        var danhSachGhe = await _context.ChiTietPhong
            .Where(x => x.idPhong == model.idPhong)
            .ToListAsync();

        var chiTietList = danhSachGhe.Select(g => new ChiTietLichChieu
        {
            idLichChieu = model.idLichChieu,
            idChiTietPhong = g.idChiTietPhong,
            idNguoiDung = null,
            trangThai = "TRONG"
        });

        _context.ChiTietLichChieu.AddRange(chiTietList);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Tạo lịch chiếu thành công + tạo ghế tự động",
            model.idLichChieu
        });
    }

    // =========================
    // UPDATE (SAFE VERSION)
    // =========================
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] LichChieu model)
    {
        var lc = await _context.LichChieu.FindAsync(id);

        if (lc == null)
            return NotFound("Không tìm thấy lịch chiếu");

        // chỉ update các field cần thiết
        lc.thoiGianBatDau = model.thoiGianBatDau;
        lc.thoiGianKetThuc = model.thoiGianKetThuc;
        lc.giaCoSo = model.giaCoSo;
        lc.trangThai = model.trangThai;

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Cập nhật thành công",
            lc.idLichChieu
        });
    }

    // =========================
    // DELETE (SOFT DELETE)
    // =========================
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var lc = await _context.LichChieu.FindAsync(id);

        if (lc == null)
            return NotFound("Không tìm thấy lịch chiếu");

        lc.trangThai = "HUY";

        await _context.SaveChangesAsync();

        return Ok("Hủy lịch chiếu thành công");
    }
}