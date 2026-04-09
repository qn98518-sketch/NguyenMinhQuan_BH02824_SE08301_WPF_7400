using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NguyenMinhQuan_BH02824_SE08301_WPF_7400
{
    public class Bill
    {
        public int totalPrice {  get; set; }
        public Guid billId { get; set; }
        public DateTime date { get; set; }
    }
}
