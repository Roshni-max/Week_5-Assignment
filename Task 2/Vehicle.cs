using System;

namespace InheritanceDemo
{
    // Base class for all vehicles.
    // Common properties and methods live here so they can be reused.
    public class Vehicle
    {
        // Basic details shared by every vehicle
        public string Brand { get; set; }
        public int Speed { get; set; }

        // Method that represents starting the vehicle
        public void Start()
        {
            Console.WriteLine($"{Brand} is starting...");
        }

        // Method for stopping the vehicle
        public void Stop()
        {
            Console.WriteLine($"{Brand} has stopped.");
        }

        // Virtual so derived classes can override and display extra info
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Brand: {Brand}");
            Console.WriteLine($"Speed: {Speed} km/h");
        }
    }
}
