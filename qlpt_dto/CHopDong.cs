using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace qlpt_dto
{
    public class CHopDong
    {
        public int Mahopdong { get; set; }
        public int Maphong { get; set; }
        public DateTime Ngaybatdau { get; set; }
        public DateTime? Ngayketthuc { get; set; }
        public double Tiencoc { get; set; }
        public double Giathuechot { get; set; }
        public string Trangthai { get; set; } = "Đang có hiệu lực";
    }
}
