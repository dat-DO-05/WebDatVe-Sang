using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebDatVe.Models;

public class LichChieu
{
    [Key]
    public int idLichChieu { get; set; }

    public int idPhim { get; set; }
    public int idPhong { get; set; }

    public DateTime thoiGianBatDau { get; set; }
    public DateTime thoiGianKetThuc { get; set; }

    public decimal giaCoSo { get; set; }

    public string trangThai { get; set; }

    // NAVIGATION
    [ForeignKey("idPhim")]
    public Phim Phim { get; set; }

    [ForeignKey("idPhong")]
    public Phong Phong { get; set; }
}