using ConsoleApp14.fixedlist;
using ConsoleApp14.ques1;
using System.Runtime.ExceptionServices;

namespace ConsoleApp14
{
    internal class Program
    {
        #region question 2
        public static void reversearr<T>(ref T[] arr)
        {
            T[] arr2 = new T[arr.Length];
            for (int i = 0; i < arr.Length; i++)
            {
                arr2[i] = arr[arr.Length - (i + 1)];
            }
            for (int i = 0; i < arr.Length; i++)
            {
                arr[i] = arr2[i];
            }
        }
        #endregion
        #region question 3
        //public static int[] EvenIndices(int[] arr)
        //{
        //    int count = 0;
        //    for (int i = 0; i < arr.Length; i++)
        //    {
        //        if (arr[i] % 2 == 0)
        //        {
        //            count++;
        //        }
        //    }

        //    int[] result = new int[count];

        //    int index = 0;
        //    for (int i = 0; i < arr.Length; i++)
        //    {
        //        if (arr[i] % 2 == 0)
        //        {
        //            result[index] = arr[i];
        //            index++;
        //        }
        //    }

        //    return result;
        //} 
        #endregion
        #region non repeated
        //public static void nonrepeatedchar(string s)
        //{
        //    int c = 0;
        //    if (s[0] != s[1])
        //    {
        //        Console.WriteLine(s[0]);
        //        return;
        //    }
        //    else if (s[s.Length - 1] != s[s.Length - 2])
        //    {
        //        Console.WriteLine(s[s.Length - 1]);
        //        return;
        //    }
        //    for (int i = 0; i < s.Length - 2; i++)
        //    {
        //        if (s[i] == s[i + 1])
        //        {
        //            c++;
        //        }
        //        if (s[i] != s[i + 1] && s[i + 1] != s[i + 2])
        //        {
        //            Console.WriteLine(s[i + 1]);
        //            return;

        //        }
        //        if (s[i] != s[i + 1] && s[i + 1] == s[i + 2])
        //        {
        //            c = 0;
        //        }
        //    }


        //} 
        #endregion
        static void Main(string[] args)
        {
            #region question 1
            //inRange<int> r = new inRange<int>(7, 2);
            //r.con = new subint();
            // Console.WriteLine(r.IsInRange(5));
            //Console.WriteLine(r.length()); 
            #endregion

            #region question 2
            //string[] arr = new string[5] {"mohamed","ahmed","ali","ramadan","ali"};
            //reversearr<string>(ref arr);
            //foreach (var item in arr)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion

            #region question 3
            //int[] arr = { 5, 2, 3, 8, 7, 6 };
            //int[] evenIndices = EvenIndices(arr);
            //foreach (var item in evenIndices)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion

            #region fixed list
            //fixedlist<double> obj = new fixedlist<double>(5);
            //obj.Add(new doubleparse());
           // Console.WriteLine("*******************************************************");
            //Console.WriteLine(obj.Get(2));
            //obj.print();
            //Console.WriteLine("============================================================");
            //fixedlist<string> obj2 = new fixedlist<string>(5);
            //obj2.Add(new stringinput());
            //Console.WriteLine(obj2.Get(2));
            //obj2.print();
            #endregion

            #region question 4
            //  nonrepeatedchar("llllkkoaa"); 
            #endregion
        }
    }
}
