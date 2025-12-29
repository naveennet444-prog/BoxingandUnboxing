using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoxingandUnboxing
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Boxing:It is a process of converting value type to reference type data type.
            //Syntax:string varname = valvarname.ToString();

            double d = 12345.20;
            string result = d.ToString();
            int a = 100;
            string intresult = a.ToString();
            Console.WriteLine("The value of intresult is:" + result);
            Console.WriteLine("The value of result is:" + intresult);
            int n = 5164;
            string gg = n.ToString();
            Console.WriteLine(gg);

            //Unboxing:It is a process of converting reference data type to values type .
            //synatx:Datatype.Parse (refrencetype varaiblename);
            //synatx: Datatype varname = Datatype.Parse(refrencetype varaiblename);
            string s = "20";
            int i = int.Parse(s);
            double dresult = double.Parse(s);

            Console.WriteLine("The value of int is:" + i);
            Console.WriteLine("The value of double  is:" + dresult);

            string dd = "1546";
            int e = int.Parse(dd);
            float bb = float.Parse(dd);
            Console.WriteLine(e);
            Console.WriteLine(bb);
            Console.ReadLine();
        }
    }
}
