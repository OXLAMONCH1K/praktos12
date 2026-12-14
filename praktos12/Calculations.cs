namespace Pract12Variant5
{
    public static class Calculations
    {
        // Объём прямоугольного параллелепипеда: V = a * b * c.
        public static double GetVolume(double a, double b, double c)
        {
            return a * b * c;
        }

        // Площадь поверхности: S = 2 * (a*b + b*c + a*c).
        public static double GetSurfaceArea(double a, double b, double c)
        {
            return 2 * (a * b + b * c + a * c);
        }

        // Сумма цифр двузначного числа.
        public static int GetDigitSum(int number)
        {
            int firstDigit = number / 10;
            int secondDigit = number % 10;
            return firstDigit + secondDigit;
        }

        // Произведение цифр двузначного числа.
        public static int GetDigitProduct(int number)
        {
            int firstDigit = number / 10;
            int secondDigit = number % 10;
            return firstDigit * secondDigit;
        }
    }
}
