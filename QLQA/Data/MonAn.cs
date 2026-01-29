using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLQA.Data
{
    internal class MonAn
    {
        public int ID { get; set; }
        public string TenMonAn { get; set; }
        public double GiaMonAn { get; set; }
        public string DonViTinh { get; set; }
        public string HinhAnMonAn { get; set; }
        //Khóa ngoại
        public int DanhMucMonID { get; set; }
        public virtual DanhMucMon DanhMucMon { get; set; }
    }
}
