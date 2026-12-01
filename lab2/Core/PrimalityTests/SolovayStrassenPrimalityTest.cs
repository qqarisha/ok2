using System;
using System.Numerics;

public class SolovayStrassenPrimalityTest: ProbabilisticPrimalityTestBase
{
    protected override bool TestOneRound(BigInteger n, BigInteger a)
    {
        var calc = new EuclideanGcdCalculator();
        var gcd = calc.Calculate(n, a);
        if (gcd != BigInteger.One) return false;

        var modcalc = new ModularExponentiationCalculator();
        var r = modcalc.Calculate(a, (n - 1) / 2, n);

        var jaccalc = new JacobiSymbolCalculator();
        var j = jaccalc.Calculate(a, n);
        BigInteger resj = j == -1 ? n - BigInteger.One : BigInteger.One;

        return (r == resj);
    }

    protected override int CalculateIterationCount(double minimumProbability)
    {
        double count = Math.Log(1 - minimumProbability) / Math.Log(0.5);
        return (int)Math.Ceiling(count);
    }
}