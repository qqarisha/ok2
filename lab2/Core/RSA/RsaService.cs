using System.Security.Cryptography;
using System;
using System.Numerics;

public class RsaService
{
    public enum PrimalityTestType
    {
        Fermat,
        SolovayStrassen,
        MillerRabin
    }

    public KeyGenerator KeyGen { get; }

    public RsaService(PrimalityTestType type, double minimumProbability, int length)
    {
        KeyGen = new KeyGenerator(type, minimumProbability, length);
    }

    public BigInteger Encrypt(BigInteger message, RsaPublicKey publicKey)
    {
        if (message < 0 || message >= publicKey.Modulus)
            throw new ArgumentOutOfRangeException(nameof(message));

        var calc = new ModularExponentiationCalculator();
        return calc.Calculate(message, publicKey.Exponent, publicKey.Modulus);
    }

    public BigInteger Decrypt(BigInteger cipherText, RsaPrivateKey privateKey)
    {
        if (cipherText < 0 || cipherText >= privateKey.Modulus)
            throw new ArgumentOutOfRangeException(nameof(cipherText));

        var calc = new ModularExponentiationCalculator();
        return calc.Calculate(cipherText, privateKey.Exponent, privateKey.Modulus);
    }

    public class KeyGenerator
    {
        private readonly IProbabilisticPrimalityTest _primalityTest;

        private readonly double _minimumProbability;

        private readonly int _length;

        public KeyGenerator(PrimalityTestType type, double minimumProbability, int length)
        {
            if (double.IsNaN(minimumProbability) || minimumProbability < 0.5 || minimumProbability >= 1)
            {
                throw new ArgumentOutOfRangeException(nameof(minimumProbability));
            }

            if (length < 16)
            {
                throw new ArgumentOutOfRangeException(nameof(length));
            }

            _minimumProbability = minimumProbability;
            _length = length;
            _primalityTest = type switch
            {
                PrimalityTestType.Fermat => new FermatPrimalityTest(),

                PrimalityTestType.SolovayStrassen => new SolovayStrassenPrimalityTest(),

                PrimalityTestType.MillerRabin => new MillerRabinPrimalityTest(),

                _ => throw new ArgumentOutOfRangeException(nameof(type))
            };
        }

        private BigInteger GeneratePrime()
        {
            while (true)
            {
                BigInteger cand = GenerateRandomCandidate();
                var res = _primalityTest.IsProbablyPrime(cand, _minimumProbability);
                if (res) return cand;
            }
        }

        private BigInteger GenerateRandomCandidate()
        {
            int byteCount = (_length + 7) / 8;
            int excessBits = byteCount * 8 - _length;

            byte[] bytes = new byte[byteCount];
            RandomNumberGenerator.Fill(bytes);
            
            bytes[0] &= (byte)(0xFF >> excessBits);
            bytes[0] |= (byte)(1 << (7 - excessBits));
            bytes[^1] |= 1;

            return new BigInteger(bytes, isUnsigned: true, isBigEndian: true);
        }

        public (BigInteger, BigInteger) GeneratePrimePair()
        {
            var p = GeneratePrime();
            var q = GeneratePrime();

            while (p == q) q = GeneratePrime();

            return (p, q);
        }

        public (RsaPublicKey, RsaPrivateKey) GenerateKeyPair()
        {
            var gcdcalc = new EuclideanGcdCalculator();
            var extcalc = new ExtendedEuclideanCalculator();
            var minDifference = BigInteger.One << (_length - 16);

            while (true)
            {
                var (p, q) = GeneratePrimePair();

                if (BigInteger.Abs(p - q) <= minDifference) continue;

                var n = p * q;
                var fi = (p - BigInteger.One) * (q - BigInteger.One);

                var e = new BigInteger(65537);

                if (e >= fi || gcdcalc.Calculate(e, fi) != BigInteger.One)
                {
                    e = new BigInteger(3);
                    while (e < fi && gcdcalc.Calculate(e, fi) != BigInteger.One) e += 2;
                }

                if (e >= fi) continue;

                var bezout = extcalc.Calculate(e, fi);
                var d = ((bezout.X % fi) + fi) % fi;

                if (new BigInteger(81) * BigInteger.Pow(d, 4) < n) continue;

                var pubkey = new RsaPublicKey(n, e);
                var privkey = new RsaPrivateKey(n, d);

                return (pubkey, privkey);
            }
        }
    }
}