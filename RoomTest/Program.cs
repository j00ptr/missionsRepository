using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoomTest
{
    internal class Program
    {
        static void Main(string[] args)
        {
            foreach (string line in File.ReadAllLines("isGhoulHereEqualsFalse.txt"))
            {
                Console.WriteLine(line);
            }

            Console.WriteLine();

            foreach (string line in File.ReadAllLines("isGhoulHereEqualsTrue.txt"))
            {
                Console.WriteLine(line);
            }
        }
    }
}
