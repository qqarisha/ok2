using System;
using System.Numerics;
using System.Collections.Generic;

int passed = 0;

void Check(string name, bool condition)
{
    if (!condition)
        throw new Exception($"ОШИБКА: {name}");

    passed++;
    Console.WriteLine($"[PASS] {name}");
}

void CheckThrows(string name, Action action)
{
    try
    {
        action();
        throw new Exception($"ОШИБКА: {name} — исключение не возникло.");
    }
    catch (ArgumentOutOfRangeException)
    {
        passed++;
        Console.WriteLine($"[PASS] {name}");
    }
}

Console.WriteLine("\n========== ПУНКТ 1 ==========");

var gcd = new EuclideanGcdCalculator();
var extended = new ExtendedEuclideanCalculator();
var binaryGcd = new BinaryGcdCalculator();
var modPow = new ModularExponentiationCalculator();

Check("Алгоритм Евклида", gcd.Calculate(48, 18) == 6);

var bezout = extended.Calculate(240, 46);

Check("Расширенный алгоритм Евклида",
    bezout.Gcd == 2 && 240 * bezout.X + 46 * bezout.Y == 2);

Check("Бинарный алгоритм Евклида", binaryGcd.Calculate(48, 18) == 6);

Check("Возведение в степень по модулю",
    modPow.Calculate(4, 13, 497) == 445);

var legendre = new LegendreSymbolCalculator();
var jacobi = new JacobiSymbolCalculator();

Check("Символ Лежандра", legendre.Calculate(2, 7) == 1);
Check("Символ Якоби", jacobi.Calculate(5, 9) == 1);

var euler = new EulerFunctionCalculator();

Check("Функция Эйлера по определению",
    euler.CalculateByDefinition(36) == 12);

Check("Функция Эйлера через разложение",
    euler.CalculateByFactorization(36) == 12);

Check("Функция Эйлера через тригонометрическую сумму",
    euler.CalculateByFourierTransform(36) == 12);

var carmichael = new CarmichaelFunctionCalculator();

Check("Функция Кармайкла", carmichael.Calculate(8) == 2);


Console.WriteLine("\n========== ПУНКТ 2 ==========");

IProbabilisticPrimalityTest[] tests =
{
    new FermatPrimalityTest(),
    new SolovayStrassenPrimalityTest(),
    new MillerRabinPrimalityTest()
};

string[] testNames =
{
    "Тест Ферма",
    "Тест Соловея — Штрассена",
    "Тест Миллера — Рабина"
};

for (int i = 0; i < tests.Length; i++)
{
    Check($"{testNames[i]}: простое число",
        tests[i].IsProbablyPrime(17, 0.99));

    Check($"{testNames[i]}: составное число",
        !tests[i].IsProbablyPrime(561, 0.99));

    Check($"{testNames[i]}: ноль",
        !tests[i].IsProbablyPrime(0, 0.99));

    Check($"{testNames[i]}: единица",
        !tests[i].IsProbablyPrime(1, 0.99));

    Check($"{testNames[i]}: отрицательное число",
        !tests[i].IsProbablyPrime(-7, 0.99));

    CheckThrows($"{testNames[i]}: некорректная вероятность",
        () => tests[i].IsProbablyPrime(97, 1.0));
}


Console.WriteLine("\n========== ПУНКТ 3 ==========");

var rsa = new RsaService(
    RsaService.PrimalityTestType.MillerRabin,
    0.99,
    32);

for (int i = 1; i <= 3; i++)
{
    var (publicKey, privateKey) = rsa.KeyGen.GenerateKeyPair();

    var n = publicKey.Modulus;
    var d = privateKey.Exponent;

    Check($"RSA {i}: совпадение модулей",
        publicKey.Modulus == privateKey.Modulus);

    Check($"RSA {i}: защита от критерия Винера",
        new BigInteger(81) * BigInteger.Pow(d, 4) >= n);

    BigInteger[] messages =
    {
        BigInteger.Zero,
        BigInteger.One,
        new BigInteger(123),
        n / 2,
        n - 1
    };

    foreach (var message in messages)
    {
        var cipher = rsa.Encrypt(message, publicKey);
        var decrypted = rsa.Decrypt(cipher, privateKey);

        Check($"RSA {i}: шифрование и расшифрование {message}",
            decrypted == message);
    }
}

Console.WriteLine("\n========== ДЕМОНСТРАЦИЯ RSA ==========");

var (demoPublicKey, demoPrivateKey) = rsa.KeyGen.GenerateKeyPair();

BigInteger demoMessage = 123;

BigInteger demoCipher = rsa.Encrypt(demoMessage, demoPublicKey);
BigInteger demoDecrypted = rsa.Decrypt(demoCipher, demoPrivateKey);

Console.WriteLine($"Исходное сообщение: {demoMessage}");
Console.WriteLine($"Зашифрованное сообщение: {demoCipher}");
Console.WriteLine($"Расшифрованное сообщение: {demoDecrypted}");

Check("Ручная демонстрация RSA",
    demoDecrypted == demoMessage);

Console.WriteLine("\n========== ПУНКТ 4 ==========");

var wiener = new WienerAttackService();


var p = new BigInteger(1009);
var q = new BigInteger(1013);

var knownN = p * q;
var knownPhi = (p - 1) * (q - 1);
var knownD = new BigInteger(5);
var knownE = (4 * knownPhi + 1) / knownD;

var attackResult = wiener.Attack(knownE, knownN);

Console.WriteLine("\nПодходящие дроби:");

foreach (var convergent in attackResult.Convergents)
{
    Console.WriteLine(
        $"{convergent.Numerator}/{convergent.Denominator}");
}

Check("Винер: восстановление d",
    attackResult.D == knownD);

Check("Винер: восстановление phi(n)",
    attackResult.Phi == knownPhi);

Check("Винер: получение подходящих дробей",
    attackResult.Convergents.Count > 0);

var knownMessage = new BigInteger(123);
var cipherText = modPow.Calculate(knownMessage, knownE, knownN);
var decryptedMessage = modPow.Calculate(
    cipherText, attackResult.D, knownN);

Check("Винер: расшифрование восстановленным ключом",
    decryptedMessage == knownMessage);


var vulnerableGenerator = new VulnerableKeyGenerator(
    RsaService.PrimalityTestType.MillerRabin,
    0.99,
    32);

for (int i = 1; i <= 5; i++)
{
    var (publicKey, privateKey) =
        vulnerableGenerator.GenerateKeyPair();

    var result = wiener.Attack(
        publicKey.Exponent,
        publicKey.Modulus);

    Check($"Винер: генерация уязвимой пары {i}",
        result.D == privateKey.Exponent);

    Check($"Винер: восстановление phi(n), пара {i}",
        result.Phi > 0);

    var message = new BigInteger(123);

    var cipher = modPow.Calculate(
        message,
        publicKey.Exponent,
        publicKey.Modulus);

    var decrypted = modPow.Calculate(
        cipher,
        result.D,
        publicKey.Modulus);

    Check($"Винер: расшифрование пары {i}",
        decrypted == message);

    Console.WriteLine(
        $"Пара {i}: исходный d = {privateKey.Exponent}, " +
        $"найденный d = {result.D}");
}

Console.WriteLine("\n==================================");
Console.WriteLine($"УСПЕШНО ПРОЙДЕНО: {passed}");
Console.WriteLine("ВСЕ ДЕМОНСТРАЦИОННЫЕ ТЕСТЫ ПРОЙДЕНЫ!");
Console.WriteLine("==================================");