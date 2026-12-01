namespace HWRentCaravan
{
    internal class Program
    {
        static void Main(string[] args)
        {
           Caravan caravan1 = new Caravan(1, "Family", 2, 5, true);
           Caravan caravan2 = new Caravan(2, "Mini", 1, 2, true);

            Console.WriteLine($"---Caravan:{caravan1.Id} - Model:{caravan1.Model} - MinGuests:{caravan1.MinGuests} - MaxGuests:{caravan1.MaxGuests} - IsAvailable:{caravan1.IsAvailable}---");
            Console.WriteLine($"---Caravan:{caravan2.Id} - Model:{caravan2.Model} - MinGuests:{caravan2.MinGuests} - MaxGuests:{caravan2.MaxGuests} - IsAvailable:{caravan2.IsAvailable}---");





        }
    }
}
