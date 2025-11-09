
class Circle
{
    public const double PI = 3.14;

    public double CalculateArea(double radius)
    {
        return PI * radius * radius;
    }

    public double CalculatePerimeter(double radius)
    {
        return 2 * PI * radius;
    }
}