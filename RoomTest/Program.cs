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
            string[] lines = File.ReadAllLines("isGhoulHereEqualsFalse.txt");

            foreach (string line in lines){
                Console.WriteLine(line);
            }
        }
    }
}
