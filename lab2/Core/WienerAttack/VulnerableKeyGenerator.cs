using System.Numerics;

public class VulnerableKeyGenerator
{
    private readonly RsaService.KeyGenerator _primeGenerator;

    public VulnerableKeyGenerator(RsaService.PrimalityTestType type, double minimumProbability, int length)
    {
        _primeGenerator = new RsaService.KeyGenerator(type, minimumProbability, length);
    }

    public (RsaPublicKey, RsaPrivateKey) GenerateKeyPair()
    {
        var gcdcalc = new EuclideanGcdCalculator();
        var extcalc = new ExtendedEuclideanCalculator();

        while (true)
        {
            var (p, q) = _primeGenerator.GeneratePrimePair();

            var n = p * q;
            var phi = (p - BigInteger.One) * (q - BigInteger.One);

            BigInteger d = 2;

            while (d < phi && new BigInteger(81) * BigInteger.Pow(d, 4) < n)
            {
                if (gcdcalc.Calculate(d, phi) == BigInteger.One) break;
                d++;
            }

            if (d >= phi || new BigInteger(81) * BigInteger.Pow(d, 4) >= n) continue;

            var bezout = extcalc.Calculate(d, phi);
            if (bezout.Gcd != BigInteger.One) continue;

            var e = ((bezout.X % phi) + phi) % phi;

            if (e <= BigInteger.One || e >= phi) continue;

            var pubkey = new RsaPublicKey(n, e);
            var privkey = new RsaPrivateKey(n, d);

            return (pubkey, privkey);
        }
    }
}