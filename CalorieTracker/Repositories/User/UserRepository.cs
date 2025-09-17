using System.Security.Cryptography;
using CalorieTracker.Data;
using CalorieTracker.Models;
using Dapper;

namespace CalorieTracker.Repositories;

public class UserRepository : IUserRepository
{
    private DataAccess _dataAccess;
    
    public UserRepository(DataAccess dataAccess)
    {
        _dataAccess = dataAccess;
    }

    public async Task<User?> GetByLogin(string login)
    {
        using var connection = _dataAccess.GetConnection();
        var sql = "SELECT id, login, password_hash AS PasswordHash, salt FROM [User] WHERE login = @login";
        var result = await connection.QueryFirstOrDefaultAsync<User>(sql, new { login });
        return result;
       
    }

    public async Task<User?> CreateUser(string login, string password)
    {
        string passwordHash = HashAlgorithms.HashPassword(password, out string stringSalt);
        using var connection = _dataAccess.GetConnection();
        
        var sql = "INSERT INTO [User] (login, password_hash, salt) VALUES (@login, @passwordHash, @stringSalt)";
        
        var result = await connection.ExecuteAsync(sql, new { login, passwordHash, stringSalt });
        
        return result > 0 ? await GetByLogin(login) : null;
        
    }

    public async Task<bool> ValidateUser(string login, string password)
    {
        var user = await GetByLogin(login);
        
        if (user.PasswordHash == null || user.Salt == null)
            throw new Exception("PasswordHash or Salt is null");
        
        return HashAlgorithms.VerifyPassword(password, user.Salt, user.PasswordHash);
    }

    public async Task<User?> DeleteUser(string login, string password)
    {
        if(!await ValidateUser(login, password))
            throw new Exception("Invalid password");
        
        using var connection = _dataAccess.GetConnection();
        
        var sql = "DELETE FROM [User] WHERE login = @login";
        
        var result = await connection.ExecuteAsync(sql, new { login });
        
        return result > 0 ? await GetByLogin(login) : null;
    }
}

public static class HashAlgorithms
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