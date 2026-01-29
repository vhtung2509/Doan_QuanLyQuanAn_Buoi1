using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLQA.Data
{
    internal class ChiTietPhieuNhap
    {
        public int ID { get; set; }
        public int DonGiaNhap { get; set; }
        public int SoLuongNhap { get; set; }

        //Khóa Ngoại
        //Phiếu nhập
        public int PhieuNhapID { get; set; }
        public virtual PhieuNhap PhieuNhap { get; set; }

        //Nhập nguyên liệu nào
        public int NguyenLieuID { get; set; }
        public virtual NguyenLieu NguyenLieu { get; set; }
    }
}
