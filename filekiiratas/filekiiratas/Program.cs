using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace filekiiratas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var nigger = new StreamWriter("cigger.txt");
            Console.Write("irjal be valamit");
            var nev = Console.ReadLine();
            nigger.Write(nev);
            nigger.Close();
        }
    }
}
