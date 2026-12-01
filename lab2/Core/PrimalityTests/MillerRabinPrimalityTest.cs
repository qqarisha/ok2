using System;
using System.Numerics;

public class MillerRabinPrimalityTest: ProbabilisticPrimalityTestBase
{
    protected override bool TestOneRound(BigInteger n, BigInteger a)
    {
        int s = 0;
        var n1 = n - 1;

        while(n1 % 2 == 0)
        {
            n1 /= 2;
            s++;
        }

        var d = n1;

        var modcalc = new ModularExponentiationCalculator();
        var x = modcalc.Calculate(a, d, n);
        if (x == BigInteger.One || x == n - BigInteger.One) return true;

        for ( int i = 1; i <= s - 1; i++ )
        {
            x = modcalc.Calculate(x, new BigInteger(2), n);
            if (x == n - BigInteger.One) return true;
            if (x == BigInteger.One) return false;
        }

        return false;
    }

    protected override int CalculateIterationCount(double minimumProbability)
    {
        double count = Math.Log(1 - minimumProbability) / Math.Log(0.25);
        return (int)Math.Ceiling(count);
    }
}