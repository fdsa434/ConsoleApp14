using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp14.fixedlist
{
    class takeint : parseinput<int>
    {
        

        public int TryParseUserDefined()
        {
            int input;
            bool flag;
            do
            {
                flag= int.TryParse(Console.ReadLine(),out input);
            } while (!flag);
                
                
            return input;
        }
    }
}
