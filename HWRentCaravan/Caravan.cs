using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HWRentCaravan
{
    internal class Caravan
    {
        public int Id { get; set; }
        public string Model { get; set; }
        public int MinGuests { get; set; }
        public int MaxGuests { get; set; }
        public bool IsAvailable { get; set; }   

        public Caravan(int id, string model, int minGuests, int maxGuests, bool isAvailable)
        {
            Id = id;
            Model = model;
            MinGuests = minGuests;
            MaxGuests = maxGuests;
            IsAvailable = isAvailable;
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Caravan ID: {Id} - Model: {Model} - Min Guests: {MinGuests} - Max Guests: {MaxGuests} - Is Available: {IsAvailable}");
        }

        public bool CanAccommodate(int guests)
        {
            if (guests >= MinGuests && guests <= MaxGuests)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool Reserve()
        {
            if (IsAvailable == true)
            {
                IsAvailable = false;
                return true;
            }
            else
            {
                return false;

            }
        }

        public void Release()
        {
           IsAvailable = true;
        }

        public static bool IsValidGuestsRange(int min, int max)
        {
            if (min > 0 && max >= min)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool ChangeGuestsRange(int newMin, int newMax)
        {
            bool isValid = IsValidGuestsRange(newMin, newMax);

            if (isValid == false)
            {
                return false;
            }
            else
            {
                MinGuests = newMin;
                MaxGuests = newMax;
                return true;
            }
        }
    }
}
