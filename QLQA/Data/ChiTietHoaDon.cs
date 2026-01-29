using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLQA.Data
{
    internal class ChiTietHoaDon
    {
        public int ID { get; set; }
        public int SoLuong { get; set; }

        //Khóa Ngoại
        public int HoaDonID { get; set; }
        public virtual HoaDon HoaDon { get; set; }

        public int MonAnID { get; set; }
        public virtual MonAn MonAn { get; set; }
    }
}
