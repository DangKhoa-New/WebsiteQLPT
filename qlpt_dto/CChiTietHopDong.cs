using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace qlpt_dto
{
    public class CChiTietHopDong
    {
        public int Mahopdong { get; set; }
        public int Makhach { get; set; }
        public string Vaitro { get; set; }
        public DateTime Ngayvao { get; set; }
        public DateTime? Ngayra { get; set; }
        public string Trangthai { get; set; } = "Đang ở";
    }
}
