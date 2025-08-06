using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp14.ques1
{
    class subdec : substraction<decimal>
    {
        public decimal sub(decimal min, decimal max)
        {
            return  max-min;
        }
    }
}
