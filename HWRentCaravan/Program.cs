using System.Net.Http.Headers;

namespace HWRentCaravan
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //caravanite
            Console.WriteLine("the caravans---------");
            Caravan caravan1 = new Caravan(1, "Family", 2, 5, true);
            Caravan caravan2 = new Caravan(2, "Mini", 1, 2, true);
            Caravan caravan3 = new Caravan(3, "Van", 4, 6, true);

            List<Caravan> caravans = new List<Caravan> { caravan1, caravan2, caravan3 };

            caravan1.PrintInfo();
            caravan2.PrintInfo();
            caravan3.PrintInfo();


            //edno ot usloviqta tam s proverki 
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


            //rezervacii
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

            //releasing
            Console.WriteLine("Releasing reservation---------");
            caravan1.Release();
            Console.WriteLine($"Release successful: {caravan1.IsAvailable}");
            caravan1.PrintInfo();
            caravan2.PrintInfo();


            //tursene po id caravani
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


            //try parse
            Console.WriteLine("proverka int.try.parse--------");
            Console.Write("enter id for caravan: ");

            string? input = Console.ReadLine();
            int id;
            bool isValid = int.TryParse(input, out id);
            if (isValid == false)
            {
                Console.WriteLine("invalid format");
            }
            else if (id <= 0)
            {
                Console.WriteLine("id must be a positive");
            }
            else
            {
                Caravan? idfound = FindById(caravans, id);

                if (idfound == null)
                {
                    Console.WriteLine("there is not a caravan like that");
                }
                else
                {
                    idfound.PrintInfo();
                }

                //proverka na gosti
                Console.WriteLine("proverka za try parse za gosti");
                Console.Write("Enter number of guests: ");

                string? guestsInput = Console.ReadLine();
                int guests;
                bool isGuestsValid = int.TryParse(guestsInput, out guests);

                if (isGuestsValid == false)
                {
                    Console.WriteLine("invalid format");
                }
                else if (guests <= 0)
                {
                    Console.WriteLine("number of guests must be a positive");
                }
                else
                {
                    bool canFit = found.CanAccommodate(guests);
                    Console.WriteLine($"Can accommodate: {canFit}");
                }



                //filtrirane bez promqna na obektite
                Console.WriteLine("free caravans");
                List<Caravan> availableCaravans = GetAvailableCaravans(caravans);

                if (availableCaravans.Count == 0)
                {
                    Console.WriteLine("no empty caravans");
                }
                else
                {
                    foreach (Caravan caravan in availableCaravans)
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

