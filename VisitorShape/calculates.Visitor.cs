using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BehavioralPatternsLab.VisitorShape
{
    public sealed class VolumeVisitor : IShapeVisitor
    {
        public double LastVolume { get; private set; }

        public void Visit(Sphere sphere)
        {
            LastVolume = (4.0 / 3.0) * Math.PI * Math.Pow(sphere.Radius, 3);
        }

        public void Visit(Cube cube)
        {
            LastVolume = Math.Pow(cube.Side, 3);
        }

        public void Visit(Parallelepiped parallelepiped)
        {
            LastVolume = parallelepiped.A * parallelepiped.B * parallelepiped.C;
        }

        public void Visit(Torus torus)
        {
            LastVolume = 2.0 * Math.Pow(Math.PI, 2) * torus.MajorRadius * Math.Pow(torus.MinorRadius, 2);
        }
    }
}
