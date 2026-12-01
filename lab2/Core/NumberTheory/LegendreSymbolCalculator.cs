using System.Numerics;

public class LegendreSymbolCalculator
{
    public int Calculate(BigInteger a, BigInteger p) //перед вызовом надо проверить что p простое
    {
        if (p < 3 || p.IsEven) throw new ArgumentOutOfRangeException(nameof(p), "p должно быть простым и нечетным"); 

        if (a % p == 0) return 0;

        var e = (p - 1) / 2;
        var calc = new ModularExponentiationCalculator();
        var r = calc.Calculate(a, e, p);

        if (r == 1) return 1;
        if (r == p - 1) return -1;
        throw new InvalidOperationException(nameof(p));
    }
}