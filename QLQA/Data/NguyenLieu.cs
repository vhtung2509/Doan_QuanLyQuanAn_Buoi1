using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace QLQA.Data
{
    internal class NguyenLieu
    {
        public int ID { get; set; }
        public string TenNguyenLieu { get; set; }
        public string DonViTinh { get; set; }
        public int SoLuongTon { get; set; }

        public virtual ObservableCollectionListSource<ChiTietPhieuNhap> ChiTietPhieuNhap { get; } = new();
    }
}
