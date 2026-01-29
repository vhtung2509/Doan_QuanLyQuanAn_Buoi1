using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.ChangeTracking;
{
    
}

namespace QLQA.Data
{
    internal class DanhMucMon
    {
        public int ID { get; set; }
        public string TenDanhMuc { get; set; }

        public virtual ObservableCollectionListSource<MonAn> MonAn { get; } = new();
    }
}
