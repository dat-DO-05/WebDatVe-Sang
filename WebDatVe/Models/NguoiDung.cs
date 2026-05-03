using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema; // Sử dụng để mapping database

namespace WebDatVe.Models;

[Table("nguoidung")] // Ép EF Core tìm đúng bảng 'nguoidung' thay vì 'NguoiDungs'
public class NguoiDung
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Xác nhận idNguoiDung là cột tự tăng
    public int idNguoiDung { get; set; }

    public string tenDangNhap { get; set; } = string.Empty; // Sửa lỗi CS8618 (Warning null)
    public string matKhau { get; set; } = string.Empty;
    public string? email { get; set; } // Dấu '?' cho phép null
    public string ten { get; set; } = string.Empty;
    public string sdt { get; set; } = string.Empty;
    public string vaiTro { get; set; } = "USER"; // Giá trị mặc định để tránh lỗi database
    public int diemTichLuy { get; set; } = 0;
}