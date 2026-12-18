using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace qlpt_dto
{
    public class CChiSoDienNuoc
    {
        public int Machiso { get; set; }
        public int Mahopdong { get; set; }
        public int Thang { get; set; }
        public int Nam { get; set; }
        public int ChisoDienCu { get; set; }
        public int ChisoDienMoi { get; set; }
        public int ChisoNuocCu { get; set; }
        public int ChisoNuocMoi { get; set; }
        public DateTime Ngayghi { get; set; } = DateTime.Now;
    }
}
