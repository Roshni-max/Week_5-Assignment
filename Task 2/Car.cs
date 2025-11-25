using System;

namespace InheritanceDemo
{
    // Car inherits from Vehicle and adds its own unique field
    public class Car : Vehicle
    {
        public int Seats { get; set; }

        // Overriding the base DisplayInfo() to include seats
        public override void DisplayInfo()
        {
            // Call the base class display so we don't repeat code
            base.DisplayInfo();
            Console.WriteLine($"Seats: {Seats}");
        }
    }
}
