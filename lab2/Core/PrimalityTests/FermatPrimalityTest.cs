using System;
using System.Numerics;

public class FermatPrimalityTest: ProbabilisticPrimalityTestBase
{
    protected override int CalculateIterationCount(double minimumProbability)
    {
        double count = Math.Log(1 - minimumProbability) / Math.Log(0.5);
        return (int)Math.Ceiling(count);
    }

    protected override bool TestOneRound(BigInteger n, BigInteger a)
    {
        var calc = new EuclideanGcdCalculator();
        var gcd = calc.Calculate(n, a);
        if (gcd != BigInteger.One) return false;

        var modcalc = new ModularExponentiationCalculator();
        var r = modcalc.Calculate(a, n - 1, n);

        if (r == BigInteger.One) return true;
        return false;
    }
}