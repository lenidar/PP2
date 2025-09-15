using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace PP2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //startCount(100);
            startCount();
        }

        static bool BitShift(bool bit, bool shift, out bool shiftNext)
        {
            bool newBit = bit;
            shiftNext = false;
            if (shift)
            {
                newBit = !bit;
                if (newBit != bit && !newBit)
                    shiftNext = true;
            }

            return newBit;
        }

        static bool[] BitCounter(bool[] bit8)
        {
            bool shiftNext = true;

            for(int x = bit8.Length - 1;  x >= 0; x--)
            {
                bit8[x] = BitShift(bit8[x], shiftNext, out shiftNext);
            }

            BitDisplay(bit8);
            return bit8;
        }

        static void BitDisplay(bool[] bits)
        {
            foreach (bool bit in bits)
            {
                if (bit)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("1\t");
                }
                else
                {
                    Console.ResetColor();
                    Console.Write("0\t");
                }
            }
            Console.WriteLine();

        }

        static void startCount(int amount)
        {
            bool[] bit8 = { false, false, false, false, false, false, false, false };
            for(int x = 0; x < amount; x++)
            {
                bit8 = BitCounter(bit8);
                Thread.Sleep(1000);
            }
        }

        static void startCount()
        {
            bool[] bit8 = { false, false, false, false, false, false, false, false };
            while (true)
            {
                bit8 = BitCounter(bit8);
                Thread.Sleep(1000);
            }
        }

    }
}
