using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BehavioralPatternsLab.VisitorShape
{
    public interface IShapeVisitor
    {
        void Visit(Sphere sphere);
        void Visit(Cube cube);
        void Visit(Parallelepiped parallelepiped);
        void Visit(Torus torus);

    }
}
