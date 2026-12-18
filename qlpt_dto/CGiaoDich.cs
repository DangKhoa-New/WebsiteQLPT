using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace qlpt_dto
{
    public class CGiaoDich
    {
        public int Magiaodich { get; set; }
        public int Mahoadon { get; set; }
        public string Phuongthuc { get; set; }
        public string MagiaodichCong { get; set; }
        public double Sotien { get; set; }
        public DateTime Thoigian { get; set; } = DateTime.Now;
        public string Trangthai { get; set; } = "Chờ";
    }
}
