using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp14.ques1
{
    class subint : substraction<int>
    {
        public int sub(int min, int max)
        {
           return max - min;
        }
    }
}
