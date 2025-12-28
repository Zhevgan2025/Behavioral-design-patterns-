using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Container
{
    interface ICarFactory
    {
        Vehicle CreateVehicle();
        Cargo CreateCargo();
        Tank CreateTank();
    }


    class BMW : Vehicle
    {
        public BMW() : base(1600, 4.2, 250, "rear", "black", "sedan") { }
    }

    class MercedesTruck : Cargo
    {
        public MercedesTruck() : base(9000, 8.0, 180, 25, 400, 6) { }
    }

    class Leopard : Tank
    {
        public Leopard() : base(62000, 7.7, 68, 120, 9, 4) { }
    }

    class GermanFactory : ICarFactory
    {
        public Vehicle CreateVehicle() => new BMW();
        public Cargo CreateCargo() => new MercedesTruck();
        public Tank CreateTank() => new Leopard();
    }


    class Peugeot : Vehicle
    {
        public Peugeot() : base(1400, 4.0, 210, "front", "blue", "hatchback") { }
    }

    class RenaultTruck : Cargo
    {
        public RenaultTruck() : base(8500, 7.5, 175, 22, 350, 4) { }
    }

    class Leclerc : Tank
    {
        public Leclerc() : base(57000, 7.3, 72, 120, 10, 3) { }
    }

    class FrenchFactory : ICarFactory
    {
        public Vehicle CreateVehicle() => new Peugeot();
        public Cargo CreateCargo() => new RenaultTruck();
        public Tank CreateTank() => new Leclerc();
    }

    class Ford : Vehicle
    {
        public Ford() : base(1700, 4.5, 240, "rear", "red", "sedan") { }
    }

    class Freightliner : Cargo
    {
        public Freightliner() : base(10000, 8.5, 190, 30, 450, 6) { }
    }

    class Abrams : Tank
    {
        public Abrams() : base(60000, 8.0, 70, 120, 10, 4) { }
    }

    class AmericanFactory : ICarFactory
    {
        public Vehicle CreateVehicle() => new Ford();
        public Cargo CreateCargo() => new Freightliner();
        public Tank CreateTank() => new Abrams();
    }
}
