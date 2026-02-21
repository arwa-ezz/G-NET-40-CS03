using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace session_3
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Q1
            //double d = 9.99;
            //int x = (int)d;
            //Console.WriteLine(x);
            // Output 9 because when we cast a double to an int ,so it keeps the whole number part and discards the decimal part
            #endregion

            #region Q2
            //int n = 5;
            //double d2 = (double)n / 2;
            //Console.WriteLine(d2);
            // we cast n to double to make sure we get we get the exact double result of devision 

            #endregion

            #region Q3
            //Console.WriteLine($"please enter yor age:");
            //int age = int.Parse(Console.ReadLine());
            #endregion

            #region Q4
            //string s = "12a";
            //int x = int.Parse(s);
            //Console.WriteLine(x);
            //System.FormatException will be thrown because the string "12a" is not in a correct format that can be parsed to an integer
            #endregion

            #region Q5
            //string s = "12a";
            //int x;

            //if (int.TryParse(s, out x))
            //{
            //    Console.WriteLine(x);
            //}
            //else
            //{
            //    Console.WriteLine("Invalid");
            //}
            #endregion

            #region Q6
            //object o = 10;
            //int a = (int)o;
            //Console.WriteLine(a + 1);
            // Output 11 because we cast the object o to an integer before adding 1 to it
            #endregion

            #region Q7
            //object o = 10;
            //long x = (long)o;
            //Console.WriteLine(x);
            // System.InvalidCastException will be thrown because we cannot cast an object that contains an integer value directly to a long type 
            #endregion

            #region Q8
            //object o = 10;
            //long x = (long)o;
            //Console.WriteLine(x);
            // System.InvalidCastException will be thrown because we cannot cast an object that contains an integer value directly to a long type
            #endregion

            #region Q9
            //string name = null;
            //Console.WriteLine(name?.Length);
            //output will be blank because the null conditional operator (?.) will return null instead of throwing a NullReferenceException
            #endregion

            #region Q10
            //string name2 = null;
            //int length = name2?.Length ?? 0;
            #endregion

            #region Q11
            //string s = null;
            //int x = int.Parse(s ?? "0");
            //Console.WriteLine(x);
            #endregion

            #region Q12
            //string s = null;
            //Console.WriteLine(s.Length);
            //System.NullReferenceException will be thrown because we are trying to access the Length  of a null string
            #endregion

            #region Q13
            //string s = null;
            //int x = Convert.ToInt32(s);
            //Console.WriteLine(x);
            //it will rin 0 because Convert.ToInt32 method returns 0 when the input string is null
            #endregion

            #region Q14
            //string s = null;
            //// A
            //int a = int.Parse(s);

            //A will throw a System.ArgumentNullException because the input string is null and cannot be parsed to an integer

            // B
            //int b = Convert.ToInt32(s);
            //Console.WriteLine(b);

            //B  output 0 because Convert.ToInt32 method returns 0 when the input string is null
            #endregion

            #region Q15
            //string user = null;
            //Console.WriteLine(user?.ToUpper() ?? "Guest");
            #endregion
        }
    }
}
