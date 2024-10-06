using QLDuASolution.ViewModels.Catalog.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuASolution.ViewModels.Catalog.DuAns
{
    public class GetManageDuAnPagingRequest:PagingRequestBase
    {
        public string Keyword { get; set; }
        public List<int> IdDuAn {  get; set; }
    }
}
