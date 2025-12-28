using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace BehavioralPatternsLab.VisitorShape
{

    internal class Program
    {
        static void Main()
        {
            var shapes = new List<Ishape>
            {
                new Sphere(3),
                new Cube(2),
                new Parallelepiped(2, 3, 4),
                new Torus(5, 2)

            };
            var VolumeVisitor = new VolumeVisitor();

            foreach (var shape in shapes)
            {
                shape.Accept(VolumeVisitor);
                Console.WriteLine($"{shape.Name} volume = {VolumeVisitor.LastVolume:F4} ");
            }




        }
    }
}
