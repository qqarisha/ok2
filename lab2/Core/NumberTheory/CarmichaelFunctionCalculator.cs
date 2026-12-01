using System.Numerics;

public class CarmichaelFunctionCalculator
{
    public BigInteger Calculate(BigInteger n)
    {
        if (n <= 0) throw new ArgumentOutOfRangeException(nameof(n));
        if (n == 1) return BigInteger.One;

        var rem = n;
        var result = BigInteger.One;

        var calc = new EuclideanGcdCalculator();

        for (BigInteger p = new BigInteger(2); p * p <= rem; p++)
        {
            int counter = 0;
            while (rem % p == 0)
            {
                rem /= p;
                counter++;
            }

            if (counter != 0)
            {
                if (p == new BigInteger(2))
                {
                    if (counter >= 3) result = (BigInteger.Pow(p, counter - 2) / calc.Calculate(BigInteger.Pow(p, counter - 2), result)) * result;
                    else result = (new BigInteger(counter) / calc.Calculate(new BigInteger(counter), result)) * result;
                }
                else
                {
                    var a = BigInteger.Pow(p, counter - 1) * (p - BigInteger.One);
                    result = (a / calc.Calculate(a, result)) * result;
                }
            }
        }

        if (rem > 1)
        {
            var a = rem - BigInteger.One;
            result = (a / calc.Calculate(a, result)) * result;
        }

        return result;
    }
}