using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FunctionOveridinfRE
{
    class Employee
    {
     public   double grosssal;
        internal virtual void calgrosssal(double basic)
        {
            double hra=0.4*basic;
            grosssal=basic+hra;
            Console.WriteLine("Employee gross sal is"+grosssal);

        }
    }
    class Manage : Employee
    {

        internal override void calgrosssal(double basic)
        {
            double hra = 0.4 * basic;
            double da=0.3*basic;
            base.grosssal = basic + hra + da;
            Console.WriteLine("Manager sal is " + grosssal);
            
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee emp=new Manage();
            emp.calgrosssal(20000);
        }
    }
}
