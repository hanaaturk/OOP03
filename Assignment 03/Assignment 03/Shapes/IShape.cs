using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_03.Shapes;

public interface IShape
{
    public double Area { get; }

    public void DisplayShapeInfo();
}
