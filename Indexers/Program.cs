using System;

namespace Indexers
{
    public class Program
    {
        private static void Main(string[] args)
        {
            MyVector mv = new MyVector(2,3);
            
            Console.WriteLine($"({mv[0]}, {mv[1]})");

            mv["A"] = -10f;
            Console.WriteLine($"({mv[0]}, {mv[1]})");
        }
    }
}
