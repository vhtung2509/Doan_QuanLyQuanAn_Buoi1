using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace QLQA.Data
{
    internal class PhieuNhap
    {
        public int ID { get; set; }
        public DateTime NgayNhap { get; set; }
        public double TongTienNhap { get; set; }

        //Khóa Ngoại
        //Nguồn nhập
        public int NhaCungCapID { get; set; }
        public virtual NhaCungCap NhaCungCap { get; set; }

        //Nhân viên nhập
        public int NhanVienID { get; set; }
        public virtual NhanVien NhanVien { get; set; }

        //Chi tiết phiếu nhập
        public virtual ObservableCollectionListSource<ChiTietPhieuNhap> ChiTietPhieuNhap { get; } = new();
    }
}
