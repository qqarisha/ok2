using System;
using System.Numerics;

public class RsaPublicKey
{
    public BigInteger Modulus { get; }
    public BigInteger Exponent { get; }

    public RsaPublicKey(BigInteger modulus, BigInteger exponent)
    {
        if (modulus <= 1) throw new ArgumentOutOfRangeException(nameof(modulus));
        if (exponent <= 0) throw new ArgumentOutOfRangeException(nameof(exponent));

        Modulus = modulus;
        Exponent = exponent;
    }
}