using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace QLQA.Data
{
    internal class HoaDon
    {
        public int ID { get; set; }
        public DateTime ThoiDiemVao { get; set; }
        public DateTime? ThoiDiemRa { get; set; }
        public int TrangThaiHoaDon { get; set; } // 0: Chưa thanh toán, 1: Đã thanh toán
        public int GiamGia { get; set; }
        public double TongTien { get; set; }

        //Khóa Ngoại
        //Liên kết để biết bàn nào
        public int BanAnID { get; set; }
        public virtual BanAn BanAn { get; set; }

        public virtual ObservableCollectionListSource<ChiTietHoaDon> ChiTietHoaDon { get; } = new();
    }
}
