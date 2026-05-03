namespace WebDatVe.Models.DTO
{
    public class TaoHoaDonRequest
    {
        public int idNguoiDung { get; set; }
        public int? idKhuyenMai { get; set; }

        public List<DatVeItem> danhSachVe { get; set; } = new();
        public List<DatDichVuItem> danhSachDichVu { get; set; } = new();
    }

    public class DatVeItem
    {
        public int idLichChieu { get; set; }
        public int idChiTietPhong { get; set; }
    }

    public class DatDichVuItem
    {
        public int idDichVu { get; set; }
        public int soLuong { get; set; }
    }
}