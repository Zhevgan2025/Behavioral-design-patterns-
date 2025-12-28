using System;
using System.Collections.Generic;
using System.Formats.Tar;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BehavioralPatternsLab.VisitorShape
{
    public sealed class Parallelepiped : Ishape 
    {
        public string Name => "Parallelepiped";
        public double A { get; }
        public double B { get; }
        public double C { get; }

        public Parallelepiped(double a, double b, double c)
        {
            if (a <= 0) throw new ArgumentOutOfRangeException(nameof(a), "A must be > 0");
            if (b <= 0) throw new ArgumentOutOfRangeException(nameof(b), "B must be > 0");
            if (c <= 0) throw new ArgumentOutOfRangeException(nameof(c), "C must be > 0");

            A = a;
            B = b;
            C = c;
        }
        public void Accept(IShapeVisitor visitor) => visitor.Visit(this);

    }
}
