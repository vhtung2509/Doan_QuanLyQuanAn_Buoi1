using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLQA.Data
{
    internal class BanAn
    {
        public int ID { get; set; }
        public int TenBan { get; set; }
        public string TrangThai { get; set; }

        //Khóa ngoại
        public int KhuVucID { get; set; }
        public virtual KhuVuc KhuVuc { get; set; }

    }
}
