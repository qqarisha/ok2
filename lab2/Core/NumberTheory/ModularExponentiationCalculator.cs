using System.Numerics;

public class ModularExponentiationCalculator
{
    public BigInteger Calculate(BigInteger value, BigInteger exponent, BigInteger modulus)
    {
        if (exponent < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(exponent), "Степень не может быть отрицательной.");
        }

        if (modulus <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(modulus), "Модуль должен быть положительным.");
        }

        var result = BigInteger.One % modulus;

        var curPow = ((value % modulus) + modulus) % modulus;
        var rExp = exponent;

        while (rExp > 0)
        {
            if (!rExp.IsEven)
            {
                result = (result * curPow) % modulus;
            }

            curPow = (curPow * curPow) % modulus;

            rExp >>= 1;
        }

        return result;

    }
}