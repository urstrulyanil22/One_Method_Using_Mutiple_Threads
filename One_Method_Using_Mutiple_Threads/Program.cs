using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace One_Method_Using_Mutiple_Threads
{
     //To Invoke One Method Using Multiple Threads
    class myclass
    {
        internal void Method()
        {
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine("Method is" + i);
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            myclass obj = new myclass();
            ThreadStart tstart= new ThreadStart(obj.Method);    
            Thread thr1 = new Thread(tstart);
            thr1.Start();
            Thread thr2 = new Thread(tstart);
            thr2.Start();
            Thread thr3 = new Thread(tstart);
            thr3.Start();
            Thread thr4 = new Thread(tstart);
            thr4.Start();
        }
    }
}
