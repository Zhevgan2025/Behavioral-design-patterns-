using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BehavioralPatternsLab.VisitorShape
{
    public sealed class Sphere : Ishape
    {
        public string Name => "Sphere";
        public double Radius { get; }

        public Sphere(double radius)
        {
            if (radius <= 0) throw new ArgumentOutOfRangeException(nameof(radius), "Radius must be > 0");
            Radius = radius;
        }

        public void Accept(IShapeVisitor visitor) => visitor.Visit(this);
    }
}
