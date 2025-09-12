using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AreaAndPerimeterOfRectangle
{
    public class Rectangle
    {
        public double Width;
        public double Heinght;

        //метод для расчета площади
        public double Area()
        {
            return Width * Heinght;
        }

        public double Perimeter()
        {
            return 2 * (Width +  Heinght);
        }
    }
}
