using System.Numerics;

public class BinaryGcdCalculator
{
    public BigInteger Calculate(BigInteger a, BigInteger b)
    {
        var ua = BigInteger.Abs(a);
        var ub = BigInteger.Abs(b);

        if (a == BigInteger.Zero || b == BigInteger.Zero) return BigInteger.Max(ua, ub);
        int shift = 0;
        while (ua.IsEven && ub.IsEven)
        {
            ua >>= 1;
            ub >>= 1;
            shift += 1;
        }

        while (ua.IsEven)
        {
            ua >>= 1;
        }

        while (ub != 0)
        {
            while (ub.IsEven)
            {
                ub >>= 1;
            }

            if (ua > ub)
            {
                (ua, ub) = (ub, ua);
            }

            ub -= ua;
        }

        return ua << shift;
    }
}