using System.Security.Cryptography;
namespace WebProposal_Part1;

public static class Passwords
{
    public static byte[] Hash(string password, byte[] salt)
    {
        return Rfc2898DeriveBytes.Pbkdf2(password, salt, 600000, HashAlgorithmName.SHA256, 32);
    }
    public static bool Verify(string password, byte[] salt, byte[] hash)
    {
        return CryptographicOperations.FixedTimeEquals(Hash(password, salt), hash);
    }
}
