using System;
using System.Numerics;
using System.Security.Cryptography;

public abstract class ProbabilisticPrimalityTestBase: IProbabilisticPrimalityTest
{
    public bool IsProbablyPrime(BigInteger value, double minimumProbability)
    {
        if (double.IsNaN(minimumProbability) || minimumProbability < 0.5 || minimumProbability >= 1) throw new ArgumentOutOfRangeException(nameof(minimumProbability));

        if (value < 2) return false;
        if (value == 2 || value == 3) return true;
        if (value % 2 == 0) return false;

        var count = CalculateIterationCount(minimumProbability);
        if (count <= 0)
        {
            throw new InvalidOperationException("Количество итераций должно быть положительным.");
        }

        for (int i = 0; i < count; i++)
        {
            BigInteger a = GetRandomBigInteger(new BigInteger(2), value - 2);

            bool res = TestOneRound(value, a);
            if (!res) return false;
        }

        return true;
    }

    protected static BigInteger GetRandomBigInteger(BigInteger minInclusive, BigInteger maxInclusive)
    {
        if (minInclusive > maxInclusive)
        {
            throw new ArgumentOutOfRangeException(nameof(maxInclusive));
        }

        if (minInclusive == maxInclusive) return minInclusive;

        BigInteger maxOffset = maxInclusive - minInclusive;

        int bitLength = (int)maxOffset.GetBitLength();
        int byteCount = (bitLength + 7) / 8;
        int excessBits = byteCount * 8 - bitLength;

        byte[] bytes = new byte[byteCount];
        BigInteger offset;

        do
        {
            RandomNumberGenerator.Fill(bytes);

            if (excessBits > 0) bytes[0] &= (byte)(0xFF >> excessBits);
            offset = new BigInteger(bytes, isUnsigned: true, isBigEndian: true);

        } while (offset > maxOffset);

        return minInclusive + offset;
    }

    protected abstract int CalculateIterationCount(double probability);

    protected abstract bool TestOneRound(BigInteger n, BigInteger a);
}