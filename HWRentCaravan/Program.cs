using System.Net.Http.Headers;

namespace HWRentCaravan
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("the caravans---------");
            Caravan caravan1 = new Caravan(1, "Family", 2, 5, true);
            Caravan caravan2 = new Caravan(2, "Mini", 1, 2, true);
            Caravan caravan3 = new Caravan(3, "Van", 4, 6, true);

            List<Caravan> caravans = new List<Caravan> { caravan1, caravan2, caravan3 };

            caravan1.PrintInfo();
            caravan2.PrintInfo();
            caravan3.PrintInfo();

            Console.WriteLine("Check up with if (part of the task)---------");
            if (caravan1.CanAccommodate(2))
            {
                Console.WriteLine("true");
            }
            else
            {
                Console.WriteLine("false");
            }
            if (caravan1.CanAccommodate(5))
            {
                Console.WriteLine("true");
            }
            else
            {
                Console.WriteLine("false");
            }
            if (caravan1.CanAccommodate(1))
            {
                Console.WriteLine("true");
            }
            else
            {
                Console.WriteLine("false");
            }
            if (caravan2.CanAccommodate(3))
            {
                Console.WriteLine("true");
            }
            else
            {
                Console.WriteLine("false");
            }

            Console.WriteLine("Reservation attempts---------");
            bool reservation1 = caravan1.Reserve();
            Console.WriteLine($"Reservation successful: {reservation1}");
            caravan1.PrintInfo();
            caravan2.PrintInfo();

            Console.WriteLine("Attempting second reservation---------");
            bool reservation2 = caravan1.Reserve();
            Console.WriteLine($"Reservation successful: {reservation2}");
            caravan1.PrintInfo();
            caravan2.PrintInfo();

            Console.WriteLine("Releasing reservation---------");
            caravan1.Release();
            Console.WriteLine($"Release successful: {caravan1.IsAvailable}");
            caravan1.PrintInfo();
            caravan2.PrintInfo();

            Console.WriteLine("Finding caravan by id---------");
            Caravan? found = FindById(caravans, 1);
            if (found == null)
            {
                Console.WriteLine("There is not a caravn with this id...");
            }
            else
            {
                found.PrintInfo();
                bool reservation = found.Reserve();
                Console.WriteLine($"Reservation succesful {reservation}");
                found.PrintInfo();
            }

            Console.WriteLine("Check up---------");
            caravan1.PrintInfo();


            Console.WriteLine("Finding caravan by id---------");
            Caravan? notFound = FindById(caravans, 99);

            if (notFound == null)
            {
                Console.WriteLine("There is not a caravn with this id...");
            }
            else
            {
                notFound.PrintInfo();
                bool isReserved = notFound.Reserve();
                Console.WriteLine($"Reservation successful: {isReserved}");
                notFound.PrintInfo();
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
    }
}

