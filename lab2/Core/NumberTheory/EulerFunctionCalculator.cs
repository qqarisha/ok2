using System.Numerics;
using System;

public class EulerFunctionCalculator
{
    public BigInteger CalculateByDefinition(BigInteger n)
    {
        if (n <= 0) throw new ArgumentOutOfRangeException(nameof(n), "n должно быть положительным");

        var fi = BigInteger.Zero;
        var calc = new EuclideanGcdCalculator();

        for (BigInteger k = BigInteger.One; k <= n; k++)
        {
            if (calc.Calculate(k, n) == BigInteger.One) fi++;
        }

        return fi;
    }

    public BigInteger CalculateByFactorization(BigInteger n)
    {
        if (n <= 0) throw new ArgumentOutOfRangeException(nameof(n), "n должно быть положительным");

        var rem = n;
        var fi = n;

        for (BigInteger p = new BigInteger(2);  p * p <= rem; p++)
        {
            if (rem % p == 0) fi = fi - fi / p;
            while (rem % p == 0) rem /= p;
        }

        if (rem > 1) fi = fi - fi / rem;
        return fi;
    }

    public BigInteger CalculateByFourierTransform(BigInteger n)
    {
        if (n <= 0) throw new ArgumentOutOfRangeException(nameof(n), "n должно быть положительным");

        double fi = 0;
        var calc = new EuclideanGcdCalculator();

        for (BigInteger k = BigInteger.One; k <= n; k++)
        {
            var gcd = (double)calc.Calculate(k, n);
            double angle = 2.0 * Math.PI * (double)k / (double)n;
            double cos = Math.Cos(angle);

            fi += gcd * cos;
        }

        return new BigInteger(Math.Round(fi));
    }
}