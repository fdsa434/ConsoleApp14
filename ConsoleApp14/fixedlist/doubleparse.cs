using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp14.fixedlist
{
    class doubleparse : parseinput<double>
    {
      

        public double TryParseUserDefined()
        {
            double input;
            bool flag;
            do
            {
                flag = double.TryParse(Console.ReadLine(), out input);
            } while (!flag);
            return input;
        }
    }
}
