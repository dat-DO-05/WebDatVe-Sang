using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using WebDatVe.Models;

[ApiController]
[Route("api/[controller]")]
public class NguoiDungController : ControllerBase
{
    private readonly AppDbContext _context;

    public NguoiDungController(AppDbContext context)
    {
        _context = context;
    }

    // =========================
    // GET ALL
    // =========================
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _context.NguoiDung
            .Select(x => new
            {
                x.idNguoiDung,
                x.tenDangNhap,
                x.email,
                x.ten,
                x.sdt,
                x.vaiTro,
                x.diemTichLuy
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
        var nd = await _context.NguoiDung.FindAsync(id);

        if (nd == null)
            return NotFound("Không tìm thấy người dùng");

        return Ok(new
        {
            nd.idNguoiDung,
            nd.tenDangNhap,
            nd.email,
            nd.ten,
            nd.sdt,
            nd.vaiTro,
            nd.diemTichLuy
        });
    }

    // =========================
    // ĐĂNG KÝ
    // =========================
    [HttpPost("dangky")]
    public async Task<IActionResult> DangKy([FromBody] NguoiDung model)
    {
        if (model == null)
            return BadRequest("Dữ liệu không hợp lệ");

        if (string.IsNullOrEmpty(model.tenDangNhap) || string.IsNullOrEmpty(model.matKhau))
            return BadRequest("Thiếu thông tin");

        // check trùng username + email
        bool trung = await _context.NguoiDung
            .AnyAsync(x => x.tenDangNhap == model.tenDangNhap || x.email == model.email);

        if (trung)
            return BadRequest("Username hoặc Email đã tồn tại");

        var hasher = new PasswordHasher<NguoiDung>();
        model.matKhau = hasher.HashPassword(model, model.matKhau);

        model.vaiTro = "USER";
        model.diemTichLuy = 0;

        _context.NguoiDung.Add(model);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Đăng ký thành công",
            model.idNguoiDung
        });
    }

    // =========================
    // ĐĂNG NHẬP
    // =========================
    [HttpPost("dangnhap")]
    public async Task<IActionResult> DangNhap([FromBody] DangNhapRequest req)
    {
        if (req == null)
            return BadRequest("Thiếu dữ liệu");

        var nd = await _context.NguoiDung
            .FirstOrDefaultAsync(x => x.tenDangNhap == req.tenDangNhap);

        if (nd == null)
            return Unauthorized("Sai tài khoản");

        var hasher = new PasswordHasher<NguoiDung>();
        var result = hasher.VerifyHashedPassword(nd, nd.matKhau, req.matKhau);

        if (result == PasswordVerificationResult.Failed)
            return Unauthorized("Sai mật khẩu");

        return Ok(new
        {
            nd.idNguoiDung,
            nd.tenDangNhap,
            nd.vaiTro
        });
    }

    // =========================
    // UPDATE (SAFE)
    // =========================
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateNguoiDungRequest model)
    {
        var nd = await _context.NguoiDung.FindAsync(id);

        if (nd == null)
            return NotFound("Không tìm thấy người dùng");

        nd.email = model.email;
        nd.ten = model.ten;
        nd.sdt = model.sdt;

        await _context.SaveChangesAsync();

        return Ok(new
        {
            nd.idNguoiDung,
            nd.ten,
            nd.email,
            nd.sdt
        });
    }

    // =========================
    // DELETE
    // =========================
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var nd = await _context.NguoiDung.FindAsync(id);

        if (nd == null)
            return NotFound("Không tìm thấy người dùng");

        _context.NguoiDung.Remove(nd);
        await _context.SaveChangesAsync();

        return Ok("Xóa thành công");
    }
}

// =========================
// DTOs
// =========================
// Thêm dấu ? hoặc gán giá trị mặc định để hết lỗi CS8618
public class DangNhapRequest
{
    public string tenDangNhap { get; set; } = string.Empty;
    public string matKhau { get; set; } = string.Empty;
}

public class UpdateNguoiDungRequest
{
    public string? email { get; set; } // Email có thể null
    public string ten { get; set; } = string.Empty;
    public string sdt { get; set; } = string.Empty;
}