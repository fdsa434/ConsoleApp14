using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp14.fixedlist
{
    class stringinput : parseinput<string>
    {
   

        public string TryParseUserDefined()
        {
            string ?input = Console.ReadLine();
            return input;
        }
    }
}
