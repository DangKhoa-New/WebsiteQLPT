using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace qlpt_dto
{
    public class CPhongTro
    {
        public int Maphong { get; set; }
        public int Maadmin { get; set; }
        public string Tenphong { get; set; }
        public string Diachi { get; set; }
        public double Giathue { get; set; }
        public float Dientich { get; set; }
        public int Songuoitoida { get; set; }
        public double Giadien { get; set; }
        public double Gianuoc { get; set; }
        public double Phidichvu { get; set; }
        public string Hinhanh { get; set; }
        public List<string> DanhSachAnh { get; set; } = new List<string>();
        public string Trangthai { get; set; } = "Trống";
        public string Mota { get; set; }
    }
}
