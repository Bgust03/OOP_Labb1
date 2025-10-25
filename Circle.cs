namespace Labb1
{
    internal class Circle
    {
        public double _radie;

        public Circle(double radie)
        {
            _radie = radie;
        }

        public double GetArea()
        {
            return Math.PI * _radie * _radie;
        }
    }
}
