using System.Numerics;

public class ExtendedEuclideanCalculator
{
    public (BigInteger Gcd, BigInteger X, BigInteger Y) Calculate(BigInteger a, BigInteger b)
    {
        var oldR = BigInteger.Abs(a);
        var r = BigInteger.Abs(b);

        var oldX = BigInteger.One;
        var x = BigInteger.Zero;
        var oldY = BigInteger.Zero;
        var y = BigInteger.One;

        if (a == BigInteger.Zero && b == BigInteger.Zero) return (a, oldX, oldY);

        while(r != 0)
        {
            BigInteger q = oldR / r;
            (oldR, r) = (r, oldR - q * r);

            (oldX, x) = (x, oldX - q * x);
            (oldY, y) = (y, oldY - q * y);
        }

        if (a < 0) oldX = -oldX;
        if (b < 0) oldY = -oldY;

        return (oldR, oldX, oldY);
    }
}