using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp14.ques1
{
    class inRange<T> where T: IComparable<T>
    {
        private T min;

        private T max;
        private substraction<T> cons;
        public substraction<T> con
        {
            set
            {
                cons = value;
            }
            get
            {
                return cons;
            }
        }
        public inRange(T min, T max)
        {
            this.min = min;
            this.max = max;

        }
        
       
        public  bool IsInRange(T value)
            {
            return value.CompareTo(min) >= 0&& value.CompareTo(max) <= 0;
            }
        public T length()
        {
            if(con is not null)
            {
                return con.sub(max, min);

            }
            throw new Exception();


        }

    }
}
