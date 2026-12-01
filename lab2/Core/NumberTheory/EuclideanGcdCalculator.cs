using System.Numerics;

public class EuclideanGcdCalculator
{
    public BigInteger Calculate(BigInteger a, BigInteger b)
    {
        var ua = BigInteger.Abs(a);
        var ub = BigInteger.Abs(b);

        if (ua < ub) (ua, ub) = (ub, ua); 

        while (ub != 0)
        {
            (ua, ub) = (ub, ua % ub);
        }

        return ua;
    }
}