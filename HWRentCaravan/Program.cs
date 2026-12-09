using System.Net.Http.Headers;
using System.Text;

namespace HWRentCaravan
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
            Caravan caravan1 = new Caravan(1, "Family", 2, 5, true);
            Caravan caravan2 = new Caravan(2, "Mini", 1, 2, true);
            Caravan caravan3 = new Caravan(3, "Van", 4, 6, true);

            List<Caravan> caravans = new List<Caravan> { caravan1, caravan2, caravan3 };

            bool rangeChanged = caravan1.ChangeGuestsRange(3, 6);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"ChangeGuestsRange(3, 6) for caravan1: {rangeChanged}");
            Console.ResetColor();
            caravan1.PrintInfo();

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("---All the caravans---");
            Console.ResetColor();

            foreach (Caravan caravan in caravans)
            {
                caravan.PrintInfo();
            }

            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.Write("Enter the id of the caravan u want: ");
                Console.ResetColor();


                string? inputId = Console.ReadLine();
                int id;
                bool isId = int.TryParse(inputId, out id);

                if (isId == false)
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("invalid format");
                    Console.ResetColor();
                }
                else if (id <= 0)
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("it has to be positive");
                    Console.ResetColor();
                }
                else
                {
                    Caravan? found = FindById(caravans, id);


                    if (found == null)
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("there is no caravan like that with that id");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("found it yay :D");
                        Console.ResetColor();
                        found.PrintInfo();

                        Console.ForegroundColor = ConsoleColor.Magenta;
                        Console.Write("enter num of guests: ");
                        Console.ResetColor();
                        string? guestsInput = Console.ReadLine();
                        int guests;
                        bool isGuests = int.TryParse(guestsInput, out guests);

                        if (isGuests == false)
                        {
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.WriteLine("invalid format");
                            Console.ResetColor();
                        }
                        else if (guests <= 0)
                        {
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.WriteLine("only positive num");
                            Console.ResetColor();
                        }
                        else
                        {
                            bool canFit = found.CanAccommodate(guests);
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine($"can accommodate {guests} guests... {canFit}");
                            Console.ResetColor();
                            if (canFit)
                            {

                                bool reserved = found.Reserve();
                                if (reserved)
                                {
                                    Console.ForegroundColor = ConsoleColor.Yellow;
                                    Console.WriteLine("reservation successful :D");
                                    Console.ResetColor();
                                }
                                else
                                {
                                    Console.ForegroundColor = ConsoleColor.Cyan;
                                    Console.WriteLine("caravan is already reserved");
                                    Console.ResetColor();
                                }
                                found.PrintInfo();
                            }
                            else
                            {
                                Console.ForegroundColor = ConsoleColor.Cyan;
                                Console.WriteLine("doesnt fit so u cant reserve it :(");
                                Console.ResetColor();
                            }
                        }
                    }
                }

                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine("\n===available caravans===");
                Console.ResetColor();
                List<Caravan> available = GetAvailableCaravans(caravans);

                if (available.Count == 0)
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("no available caravans :(");
                    Console.ResetColor();
                }
                else
                {
                    foreach (Caravan caravan in available)
                    {
                        caravan.PrintInfo();
                    }
                }
            }
            static Caravan? FindById(List<Caravan> caravans, int id)
            {
                foreach (Caravan caravan in caravans)
                {
                    if (caravan.Id == id)
                    {
                        return caravan;
                    }
                }
                return null;

            }

            static List<Caravan> GetAvailableCaravans(List<Caravan> caravans)
            {
                List<Caravan> available = new List<Caravan>();

                foreach (Caravan caravan in caravans)
                {
                    if (caravan.IsAvailable == true)
                    {
                        available.Add(caravan);
                    }
                }

                return available;
            }
        }
    }
}

