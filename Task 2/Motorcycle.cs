using System;

namespace InheritanceDemo
{
    // Motorcycle also inherits from Vehicle and adds its own property
    public class Motorcycle : Vehicle
    {
        public bool HasCarrier { get; set; }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Carrier Attached: {HasCarrier}");
        }
    }
}
