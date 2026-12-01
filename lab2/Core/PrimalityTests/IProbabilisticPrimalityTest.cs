using System.Numerics;

public interface IProbabilisticPrimalityTest
{
    bool IsProbablyPrime(BigInteger value, double minimumProbability);
}