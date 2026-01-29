using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace QLQA.Data
{
    internal class NhanVien
    {
        public int ID { get; set; }
        public string HoTenNhanVien { get; set; }
        public DateTime NgaySinh { get; set; }
        public string GioiTinh { get; set; }
        public string DiaChi { get; set; }
        public string SoDienThoai { get; set; }
        public string LuongCoBan { get; set; }

        //Khóa Ngoại
        //Nhân viên thuộc chức vụ nào
        public int ChucVuID { get; set; }
        public virtual ChucVu ChucVu { get; set; }

        //Tài khoản nhân viên (Admin or Staff)
        public virtual ObservableCollectionListSource<TaiKhoan> TaiKhoan { get; } = new();

        //Nhân viên đã lập hóa đơn nào
        public virtual ObservableCollectionListSource<HoaDon> HoaDon { get; } = new();
    }
}
