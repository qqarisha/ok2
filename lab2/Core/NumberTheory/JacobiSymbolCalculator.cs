using System;
using System.Numerics;

public class JacobiSymbolCalculator
{
    public int Calculate(BigInteger a, BigInteger n)
    {
        if (n <= 0 || n.IsEven) throw new ArgumentOutOfRangeException(nameof(n), "n должно быть положительным и нечетным");

        var newA = ((a % n) + n) % n;
        var newN = n;
        var result = 1;

        while (newA != 0)
        {
            while (newA.IsEven)
            {
                newA >>= 1;
                if (newN % 8 == 3 || newN % 8 == 5) result *= (-1);
            }

            (newA, newN) = (newN, newA);
            if (newA % 4 == 3 && newN % 4 == 3) result *= (-1);

            newA %= newN;
        }

        if (newN == BigInteger.One) return result;
        return 0;
    }
}