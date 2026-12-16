using System.Security.Cryptography;

namespace StudentRecordsSystem;

internal static class PasswordHasher
{
    private const int SaltSize = 16;
    private const int HashSize = 32;
    private const int Iterations = 600_000;

    public static byte[] CreateSalt() => RandomNumberGenerator.GetBytes(SaltSize);

    public static byte[] HashPassword(string password, byte[] salt) =>
        Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            Iterations,
            HashAlgorithmName.SHA256,
            HashSize);

    public static bool VerifyPassword(string password, byte[] salt, byte[] expectedHash)
    {
        if (salt.Length != SaltSize || expectedHash.Length != HashSize)
        {
            return false;
        }

        byte[] actualHash = HashPassword(password, salt);
        return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
    }
}
