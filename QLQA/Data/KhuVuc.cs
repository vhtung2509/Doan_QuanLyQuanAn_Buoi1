using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace QLQA.Data
{
    internal class KhuVuc
    {
        public int ID { get; set; }
        public string TenKhuVuc { get; set; }
        public virtual ObservableCollectionListSource<BanAn> BanAn { get; } = new();
    }
}
