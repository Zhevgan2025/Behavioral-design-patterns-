using System;

namespace Container
{
    internal class Program
    {
        static void Main()
        {
            var container = new Container();

            ICarFactory factory = new GermanFactory();

            var car1 = factory.CreateVehicle();
            var car2 = factory.CreateCargo();
            var car3 = factory.CreateTank();

            container.Add(car1);
            container.Add(car2);
            container.Add(car3);

            Console.WriteLine();
            Console.WriteLine("---- Changing properties ----");

            car1.Color = "white";
            car1.MaxSpeed = 280;

            car2.Tonnage = car2.Tonnage + 5;
            car2.AxlesCount = 8;

            car3.CrewSize = car3.CrewSize + 1;
            car3.ShotsPerMinute = 20;

            Console.WriteLine();
            Console.WriteLine("Done. Press any key...");
            Console.ReadKey();
        }
    }
}

