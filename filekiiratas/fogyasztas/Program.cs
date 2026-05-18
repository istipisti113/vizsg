using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace fogyasztas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var nyers = (from x in new StreamReader("auto_fogyasztas.txt").ReadToEnd().Split('\n') select x.Trim()).ToList();
            int auto = 0;
            var a = new StreamWriter("jelentes.txt");
            for (int i = 0; i < nyers.Count-1; i += 3)
            {
                auto++;
                a.WriteLine( $"{auto,-4}{nyers[i],-50}{nyers[i + 1], -5}{nyers[i + 2], -5}{((Convert.ToDouble(nyers[i+2])/Convert.ToDouble(nyers[i+1])) > 1.3 ? "nagyon eltér" : "")}");
            }
            a.Close();
            Console.ReadLine(); 

        }
    }
}
