using QLDuASolution.ViewModels.Catalog.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuASolution.ViewModels.Catalog.TaiKhoan
{
    public class TaiKhoanPagingRequest: PagingRequestBase
    {
        public string KeyWord { get; set; }
    }
}
