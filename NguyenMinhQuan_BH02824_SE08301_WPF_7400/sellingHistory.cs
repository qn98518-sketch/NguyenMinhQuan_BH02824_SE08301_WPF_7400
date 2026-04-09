using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NguyenMinhQuan_BH02824_SE08301_WPF_7400
{
    public class sellingHistory
    {
        public Guid sellId {  get; set; }
        public Guid sellBillId { get; set; }
        public Guid sellEmployeeId { get; set; }

        public int benefit {  get; set; }
    }
}
