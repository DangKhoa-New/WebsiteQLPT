using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace qlpt_dto
{
    public class CKhachThue
    {
        public int Makhach { get; set; }
        public string Email { get; set; }
        public string Matkhau { get; set; }
        public string Hoten { get; set; }
        public string Cccd { get; set; }
        public string Sdt { get; set; }
        public DateTime Ngaytao { get; set; } = DateTime.Now;
    }
}
