using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebDatVe.Models;

public class ChiTietLichChieu
{
    [Key]
    public int idChiTiet { get; set; }

    public int idLichChieu { get; set; }
    public int idChiTietPhong { get; set; }

    public int? idNguoiDung { get; set; }

    public string trangThai { get; set; }
    public DateTime? thoiGianGiu { get; set; }

    [ForeignKey("idChiTietPhong")]
    public ChiTietPhong ChiTietPhong { get; set; }

    [ForeignKey("idLichChieu")]
    public LichChieu LichChieu { get; set; }
}