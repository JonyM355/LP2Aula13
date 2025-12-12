using System;
using System.Threading;

namespace FrogRace
{
    public class Program
    {
        //não é para usar static
        private static Random rd;
        private static object randomlock;

        private static void Main(string[] args)
        {
            Thread T_One = new Thread(ParameterizedThreadStart);
            Thread T_Two = new Thread(ParameterizedThreadStart);
            Thread T_Three = new Thread(ParameterizedThreadStart);

            T_One.Name = "T_One";
            T_Two.Name = "T_Two";
            T_Three.Name = "T_Three";

            T_One.Start(1);
            T_Two.Start(2);
            T_Three.Start(3);

            T_Three.Join();
            T_Two.Join();
            T_One.Join();
        }

        private static void ParameterizedThreadStart(object frogId)
        {
            int fid = (int)frogId;
            
            //ex1 Random rd = new Random();

            for (int i= 0; i < 10; i++)
            {
                int waitTime;

                lock(randomlock)
                {
                    waitTime = rd.Next(1001); 
                }
                Thread.Sleep(waitTime);
                Console.WriteLine("Rã {0} deu salto {1} (thread {2})",
                    fid, i + 1, Thread.CurrentThread.Name);
            }
        }
    }
}
