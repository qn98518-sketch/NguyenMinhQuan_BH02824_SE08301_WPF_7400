using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace NguyenMinhQuan_BH02824_SE08301_WPF_7400
{
    public class Employee
    {
        public Guid Idd { get; set; }
        public string FullNamee { get; set; }
        public DateTime DoB { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Address {  get; set; }
        public string Phone {  get; set; }
        public string IDcard { get; set; }

        public Employee(Guid idd, string namee) 
        { 
            this.Idd = idd;
            this.FullNamee = namee;
        }
        //public override string ToString()
        //{
        //    return FullNamee;
        //}
    }
}
