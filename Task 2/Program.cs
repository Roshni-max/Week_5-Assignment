using System;
using InheritanceDemo;

class Program
{
    static void Main()
    {
        // Creating a Car object
        Car car = new Car()
        {
            Brand = "Toyota",
            Speed = 180,
            Seats = 5
        };

        Console.WriteLine("=== Car Details ===");
        car.Start();
        car.DisplayInfo();
        car.Stop();

        Console.WriteLine();

        // Creating a Motorcycle object
        Motorcycle bike = new Motorcycle()
        {
            Brand = "Yamaha",
            Speed = 120,
            HasCarrier = true
        };

        Console.WriteLine("=== Motorcycle Details ===");
        bike.Start();
        bike.DisplayInfo();
        bike.Stop();

        Console.WriteLine();
    }
}
