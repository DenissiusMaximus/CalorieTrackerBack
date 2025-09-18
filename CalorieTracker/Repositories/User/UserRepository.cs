using System.Data;
using System.Security.Cryptography;
using CalorieTracker.Models;
using Dapper;

namespace CalorieTracker.Repositories;

public class UserRepository : IUserRepository
{
    private IDbConnection _db;
    
    public UserRepository(IDbConnection db)
    {
        _db = db;
    }

    public async Task<User?> GetByLogin(string login)
    {
        try
        {
            // using var connection = _dataAccess.GetConnection();
            var sql = "SELECT id, login, password_hash AS PasswordHash, salt FROM [User] WHERE login = @login";
            var result = await _db.QueryFirstOrDefaultAsync<User>(sql, new { login });
            
            return result;
        }
        catch
        {
            throw new Exception("Failed to get user from database");
        }
       
    }

    public async Task<User?> CreateUser(string login, string password)
    {
        try
        {
            string passwordHash = HashAlgorithms.HashPassword(password, out string stringSalt);
            // using var connection = _dataAccess.GetConnection();
            
            var sql = "INSERT INTO [User] (login, password_hash, salt) VALUES (@login, @passwordHash, @stringSalt)";
            
            var result = await _db.ExecuteAsync(sql, new { login, passwordHash, stringSalt });
            
            return result > 0 ? await GetByLogin(login) : null;
        }
        catch
        {
            throw new Exception("Failed create user");
        }
        
    }

    public async Task<bool> ValidateUser(string login, string password)
    {
        try
        {
            var user = await GetByLogin(login);
            
            if (user.PasswordHash == null || user.Salt == null)
                throw new Exception("PasswordHash or Salt is null");
            
            return HashAlgorithms.VerifyPassword(password, user.Salt, user.PasswordHash);
        }
        catch
        {
            throw new Exception("Failed create user");
        }
    }

    public async Task<User?> DeleteUser(string login, string password)
    {
        try
        {
            if(!await ValidateUser(login, password))
                throw new Exception("Invalid password");
            
            // using var connection = _dataAccess.GetConnection();
            
            var sql = "DELETE FROM [User] WHERE login = @login";
            
            var result = await _db.ExecuteAsync(sql, new { login });
            
            return result > 0 ? await GetByLogin(login) : null;
        }
        catch
        {
            throw new Exception("Failed create user");
        }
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