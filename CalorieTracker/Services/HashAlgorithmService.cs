using System.Security.Cryptography;

namespace CalorieTracker.Services;

public static class HashAlgorithmService
{
    public static string HashPassword(string password, out string stringSalt)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        stringSalt = Convert.ToBase64String(salt);
        
        var hash = Rfc2898DeriveBytes.Pbkdf2(
            password, 
            salt, 
            iterations: 100_000, 
            HashAlgorithmName.SHA256, 
            32); 
        return Convert.ToBase64String(hash);
    }
    
    public static bool VerifyPassword(string password, string salt, string hash)
    {
        byte[] saltBytes = Convert.FromBase64String(salt);
        
        var hashToCheck = Rfc2898DeriveBytes.Pbkdf2(password, saltBytes, 100_000, HashAlgorithmName.SHA256, 32);
        return hashToCheck.SequenceEqual(Convert.FromBase64String(hash));
    }
}