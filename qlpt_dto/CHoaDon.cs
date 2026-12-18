using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace qlpt_dto
{
    public class CHoaDon
    {
        public int Mahoadon { get; set; }
        public int Mahopdong { get; set; }
        public int Machiso { get; set; }
        public int Thang { get; set; }
        public int Nam { get; set; }
        public double Tienphong { get; set; }
        public double Tiendien { get; set; }
        public double Tiennuoc { get; set; }
        public double Tiendichvu { get; set; }
        public double Tongtien { get; set; }
        public string Trangthai { get; set; } = "Chưa thanh toán";
        public DateTime Ngaylap { get; set; } = DateTime.Now;
    }
}
