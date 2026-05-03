using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebDatVe.Models;

[ApiController]
[Route("api/[controller]")]
public class ChiTietHoaDonController : ControllerBase
{
    private readonly AppDbContext _context;

    public ChiTietHoaDonController(AppDbContext context)
    {
        _context = context;
    }

    // =========================
    // GET BY HOA DON (FULL INFO)
    // =========================
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int idHoaDon)
    {
        var data = await _context.ChiTietHoaDon
            .Where(x => x.idHoaDon == idHoaDon)
            .Select(x => new
            {
                x.idChiTiet,
                x.loaiSanPham,
                x.soLuong,
                x.donGia,
                x.thanhTien,

                // VE INFO
                Ve = x.idVe != null ? _context.Ve
                    .Where(v => v.idVe == x.idVe)
                    .Select(v => new
                    {
                        v.idVe,
                        v.giaTien,
                        LichChieu = _context.LichChieu
                            .Where(l => l.idLichChieu == v.idLichChieu)
                            .Select(l => new
                            {
                                l.thoiGianBatDau,
                                Phim = _context.Phim
                                    .Where(p => p.idPhim == l.idPhim)
                                    .Select(p => p.tenPhim)
                                    .FirstOrDefault()
                            }).FirstOrDefault()
                    }).FirstOrDefault() : null,

                // DICH VU INFO
                DichVu = x.idDichVu != null ? _context.DichVu
                    .Where(d => d.idDichVu == x.idDichVu)
                    .Select(d => new
                    {
                        d.tenDichVu,
                        d.loaiDichVu
                    }).FirstOrDefault() : null
            })
            .ToListAsync();

        return Ok(data);
    }

    // =========================
    // GET BY ID (FULL DETAIL)
    // =========================
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var ct = await _context.ChiTietHoaDon
            .Where(x => x.idChiTiet == id)
            .Select(x => new
            {
                x.idChiTiet,
                x.loaiSanPham,
                x.soLuong,
                x.donGia,
                x.thanhTien
            })
            .FirstOrDefaultAsync();

        if (ct == null)
            return NotFound("Không tìm thấy chi tiết hóa đơn");

        return Ok(ct);
    }
}