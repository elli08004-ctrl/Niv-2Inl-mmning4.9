using System;

namespace niv2upg4._9
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hur många X per grupp?");
            int x = int.Parse(Console.ReadLine());
            Console.WriteLine("Hur många O per grupp?");
            int o = int.Parse(Console.ReadLine());
            Console.WriteLine("Hur många O-grupper per rad?");
            int Og = int.Parse(Console.ReadLine());
            Console.WriteLine("Hur många rader?");
            int rad = int.Parse(Console.ReadLine());

            string mönster = new string('X', x) + '-' + new string('O', o) + '-';
            string mön = new string('X', x);

            for (int i = 0;  i < rad; i++)
            {
                string radText = "";

                for(int j = 0; j < Og; j++)
                {
                    
                    Console.Write(mönster);
                    
                }
                Console.Write(mön);
                Console.WriteLine();
            }


        }
    }
}