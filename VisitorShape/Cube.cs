using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BehavioralPatternsLab.VisitorShape
{
    public sealed class Cube : Ishape
    {
        public string Name => "Cube";

        public double Side { get; }

        public Cube(double side)
        {
            if (side <= 0) throw new ArgumentOutOfRangeException(nameof(side), "Side must be > 0");
            Side = side;
        }

        public void Accept(IShapeVisitor visitor) => visitor.Visit(this);
    }
}
