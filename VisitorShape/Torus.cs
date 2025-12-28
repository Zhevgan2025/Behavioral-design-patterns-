using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BehavioralPatternsLab.VisitorShape
{
    public sealed class Torus : Ishape
    {
        public string Name => "Torus";

        public double MajorRadius { get; }
        public double MinorRadius { get; }

        public Torus(double majorRadius, double minorRadius)
        {
            if (majorRadius <= 0) throw new ArgumentOutOfRangeException(nameof(majorRadius), "Major radius must be > 0");
            if (minorRadius <= 0) throw new ArgumentOutOfRangeException(nameof(minorRadius), "Minor radius must be > 0");
            if (majorRadius <= minorRadius)
                throw new ArgumentException("For a proper torus: MajorRadius must be > MinorRadius");

            MajorRadius = majorRadius;
            MinorRadius = minorRadius;
        }
        public void Accept(IShapeVisitor visitor) => visitor.Visit(this);
    }
}
