using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AreaAndPerimeterOfRectangle
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите длину прямоугольника");
            int heinght = int.Parse(Console.ReadLine());

            Console.WriteLine("Введите ширину прямоугольника");
            int width = int.Parse(Console.ReadLine());

            // создание объекта класса Rectangle
            Rectangle rectangle = new Rectangle();

            rectangle.Width = width;
            rectangle.Heinght = heinght;

            Console.WriteLine($"Площадь: {rectangle.Area()} Периметр: {rectangle.Perimeter()}");
        }
    }
}
