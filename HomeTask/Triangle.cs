using System;

namespace HomeTask
{
    public static class Triangle
    {
        public static double CalcCircleArea(double bese, double height)
        {
            return  0.5 * bese * height;
        }
        public static double CalcTrianglePerimeter(double side1, double side2, double side3)
        {
            return side1 + side2 + side3;
        }
    }
}
