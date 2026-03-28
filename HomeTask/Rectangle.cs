using System;

namespace HomeTask
{
    public static class Rectangle
    {
        public static double CalcCircleArea(double width,double height)
        {
            return width * height;
        }
        public static double CalcPerimeter(double width, double height)
        {
            return 2 * (width + height);
        }
    }
}
