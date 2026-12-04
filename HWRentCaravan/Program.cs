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

            //caravan1.CanAccommodate(2);
            //caravan1.CanAccommodate(5);
            //caravan1.CanAccommodate(1);
            //caravan2.CanAccommodate(3);

            if (caravan1.CanAccommodate(2))
            {
                Console.WriteLine("Caravan1 can accommodate 2 guests.");
            }
            else
            {
                Console.WriteLine("Caravan1 cannot accommodate 2 guests.");
            }
            if (caravan1.CanAccommodate(5))
            {
                Console.WriteLine("Caravan1 can accommodate 5 guests.");
            }
            else
            {
                Console.WriteLine("Caravan1 cannot accommodate 5 guests.");
            }
            if (caravan1.CanAccommodate(1))
            {
                Console.WriteLine("Caravan1 can accommodate 1 guest.");
            }
            else
            {
                Console.WriteLine("Caravan1 cannot accommodate 1 guest.");
            }
            if (caravan2.CanAccommodate(3))
            {
                Console.WriteLine("Caravan2 can accommodate 3 guests.");
            }
            else
            {
                Console.WriteLine("Caravan2 cannot accommodate 3 guests.");
            }



        }
    }
}
