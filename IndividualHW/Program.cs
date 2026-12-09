using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IndividualHW
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.Write("enter points: ");
            Console.ResetColor();

            int points = int.Parse(Console.ReadLine());
            bool isValid = points >= 1 && points <= 10;
            bool isInvalid = points < 1 || points > 10;


            Console.WriteLine($"isValid: {isValid}");
            Console.WriteLine($"isInvalid: {isInvalid}");

            bool hasBonus = isValid && points >= 8;

            if (hasBonus)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("u have bonus");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("no bonus");
                Console.ResetColor();

            }
        }
    }
}
