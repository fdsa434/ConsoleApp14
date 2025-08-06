using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp14.fixedlist
{
    class fixedlist<T>
    {
        public T[] arr;
        private int capacity;

        public fixedlist( int  capacity)
        {
         
            this.capacity = capacity;
            arr = new T[capacity];
        }
        public void Add(parseinput<T> parser)
        {
            int d = 0;
            while (d < capacity)
            {
                Console.Write($"Enter value {d + 1}: ");
                T value = parser.TryParseUserDefined();
                arr[d] = value;
                d++;
            }
        }
        public T Get(int index)
        {
            if (index < 0 || index >= capacity)
            {
                throw new IndexOutOfRangeException($"Invalid index: {index}. Valid range is 0 to {capacity - 1}.");
            }

            return arr[index];
        }
        public void print()
        {
            foreach (var item in arr)
            {
                Console.WriteLine(item);
            }
        }

    }
}
