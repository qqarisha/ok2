using System;
using System.Numerics;
using System.Collections.Generic;

public class WienerAttackService
{
    public (BigInteger D, BigInteger Phi, List<Convergent> Convergents) Attack(BigInteger e, BigInteger n)
    {
        if (e <= 0 || n <= 1 || e >= n) throw new ArgumentOutOfRangeException();

        var coefficients = GetContinuedFractionCoefficients(e, n);
        var convergents = GetConvergents(coefficients);

        for (int  i = 0; i < convergents.Count; i++)
        {
            var k = convergents[i].Numerator;
            var d = convergents[i].Denominator;

            if (k <= 0 || d <= 0) continue;

            var numerator = e * d - 1;
            if (numerator % k != 0) continue;
            var phi = numerator / k;
            if (phi <= 0) continue;

            var sum = n - phi + 1;
            var discriminant = sum * sum - 4 * n;

            if (discriminant < 0) continue;

            var root = IntegerSquareRoot(discriminant);
            if (root * root != discriminant) continue;

            if ((sum + root).IsEven == false) continue;

            var p = (sum + root) / 2;
            var q = (sum - root) / 2;

            if (p <= 1 || q <= 1) continue;
            if (p * q != n) continue;
            if ((p - 1) * (q - 1) != phi) continue;

            return (d, phi, convergents);
        }

        throw new InvalidOperationException("Не удалось восстановить закрытый ключ.");
    }

    private BigInteger IntegerSquareRoot(BigInteger value)
    {
        if (value < 0) throw new ArgumentOutOfRangeException(nameof(value));
        if (value == BigInteger.Zero || value == BigInteger.One) return value;

        var cur = value;

        while (true)
        {
            BigInteger next = (cur + value / cur) / 2;

            if (next >= cur) return cur;

            cur = next;
        }
    }

    private List<BigInteger> GetContinuedFractionCoefficients(BigInteger e, BigInteger n)
    {
        var coefficients = new List<BigInteger>();

        while(n != 0)
        {
            coefficients.Add(e / n);
            (e, n) = (n, e % n);
        }

        return coefficients;
    }

    public List<Convergent> GetConvergents(List<BigInteger> coefficients)
    {
        BigInteger prevPrevNumerator = 0;
        BigInteger prevNumerator = 1;

        BigInteger prevPrevDenominator = 1;
        BigInteger prevDenominator = 0;

        var res = new List<Convergent>();

        for (int i = 0; i < coefficients.Count; i++)
        {
            BigInteger newnum = coefficients[i] * prevNumerator + prevPrevNumerator;
            BigInteger newden = coefficients[i] * prevDenominator + prevPrevDenominator;

            res.Add(new Convergent { Numerator = newnum, Denominator = newden });

            prevPrevNumerator = prevNumerator;
            prevNumerator = newnum;

            prevPrevDenominator = prevDenominator;
            prevDenominator = newden;
        }

        return res;
    }
}