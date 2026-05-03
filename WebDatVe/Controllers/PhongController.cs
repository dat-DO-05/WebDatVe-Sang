using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebDatVe.Models;

[ApiController]
[Route("api/[controller]")]
public class PhongController : ControllerBase
{
    private readonly AppDbContext _context;

    public PhongController(AppDbContext context)
    {
        _context = context;
    }

    // =========================
    // GET ALL
    // =========================
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _context.Phong.ToListAsync();
        return Ok(data);
    }

    // =========================
    // GET BY ID
    // =========================
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var phong = await _context.Phong.FindAsync(id);

        if (phong == null)
            return NotFound("Không tìm thấy phòng");

        return Ok(phong);
    }

    // =========================
    // CREATE + AUTO CREATE SEATS
    // =========================
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Phong model)
    {
        if (model == null)
            return BadRequest("Dữ liệu không hợp lệ");

        _context.Phong.Add(model);
        await _context.SaveChangesAsync();

        // =========================
        // AUTO GENERATE SEATS
        // =========================
        var danhSachGhe = new List<ChiTietPhong>();

        int soHang = 5;      // A-E
        int soCot = 10;      // 1-10

        for (int i = 0; i < soHang; i++)
        {
            char hang = (char)('A' + i);

            for (int j = 1; j <= soCot; j++)
            {
                danhSachGhe.Add(new ChiTietPhong
                {
                    idPhong = model.idPhong,
                    soGhe = $"{hang}{j}",
                    loaiGhe = (i < 2) ? "VIP" : "THUONG",
                    heSoGia = (i < 2) ? 1.5m : 1.0m
                });
            }
        }

        _context.ChiTietPhong.AddRange(danhSachGhe);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Tạo phòng + sinh ghế thành công",
            model.idPhong
        });
    }

    // =========================
    // UPDATE
    // =========================
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Phong model)
    {
        var phong = await _context.Phong.FindAsync(id);

        if (phong == null)
            return NotFound("Không tìm thấy phòng");

        phong.tenPhong = model.tenPhong;
        phong.loaiPhong = model.loaiPhong;
        phong.soLuongGhe = model.soLuongGhe;

        await _context.SaveChangesAsync();

        return Ok(phong);
    }

    // =========================
    // DELETE
    // =========================
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var phong = await _context.Phong.FindAsync(id);

        if (phong == null)
            return NotFound("Không tìm thấy phòng");

        _context.Phong.Remove(phong);
        await _context.SaveChangesAsync();

        return Ok("Xóa thành công");
    }
}