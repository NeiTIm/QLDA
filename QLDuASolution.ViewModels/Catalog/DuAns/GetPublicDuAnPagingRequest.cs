using QLDuASolution.ViewModels.Catalog.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuASolution.ViewModels.Catalog.DuAns
{
    public class GetPublicDuAnPagingRequest : PagingRequestBase
    {
        public int IdDuAn { get; set; }
    }
}
