using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLQA.Data
{
    internal class TaiKhoan
    {
        public int ID { get; set; }
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
        public string Quyen { get; set; } //Admin or Staff
        //Khóa Ngoại
        //Tài khoản của nhân viên nào
        public int NhanVienID { get; set; }
        public virtual NhanVien NhanVien { get; set; }
    }
}
