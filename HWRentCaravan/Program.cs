namespace HWRentCaravan
{
    internal class Program
    {
        static void Main(string[] args)
        {
           Caravan caravan1 = new Caravan(1, "Family", 2, 5, true);
           Caravan caravan2 = new Caravan(2, "Mini", 1, 2, true);

           caravan1.PrintInfo();
           caravan2.PrintInfo();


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


            bool reservation1 = caravan1.Reserve();
            Console.WriteLine($"Reservation successful: {reservation1}");
            caravan1.PrintInfo();
            caravan2 .PrintInfo();

            bool reservation2 = caravan1.Reserve();
            Console.WriteLine($"Reservation successful: {reservation2}");
            caravan1.PrintInfo();
            caravan2.PrintInfo();

            caravan1.Release();
            Console.WriteLine($"Release successful: {caravan1.IsAvailable}");
            caravan1.PrintInfo();
            caravan2.PrintInfo();

           
        }
    }
}
