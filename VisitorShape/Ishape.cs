using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BehavioralPatternsLab.VisitorShape
{
    public interface Ishape
    {
        string Name { get; }
        public void Accept(IShapeVisitor visitor);
    }
}
