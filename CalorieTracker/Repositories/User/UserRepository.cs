using System.Data;
using CalorieTracker.Models;
using CalorieTracker.Services;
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
            string passwordHash = HashAlgorithmService.HashPassword(password, out string stringSalt);
            
            var sql = "INSERT INTO [User] (login, password_hash, salt) VALUES (@login, @passwordHash, @stringSalt)";
            
            var result = await _db.ExecuteAsync(sql, new { login, passwordHash, stringSalt });
            
            return result > 0 ? await GetByLogin(login) : null;
        }
        catch
        {
            throw new Exception("Failed create user");
        }
        
    }

    public async Task<User?> ValidateUser(string login, string password)
    {
        try
        {
            var user = await GetByLogin(login);
            
            if (user.Salt == null)
                throw new Exception("Salt is null");

            if (HashAlgorithmService.VerifyPassword(password, user.Salt, user.PasswordHash))
            {
                return user;
            }
            else
            {
                throw new Exception("Invalid password or username");
            }
        }
        catch
        {
            throw new Exception("Error validating user");
        }
    }

    public async Task<User?> DeleteUser(string login, string password)
    {
        try
        {
            if(await ValidateUser(login, password) is null)
                throw new Exception("Invalid password");
            
            var sql = "DELETE FROM [User] WHERE login = @login";
            
            var result = await _db.ExecuteAsync(sql, new { login });
            
            return result > 0 ? await GetByLogin(login) : null;
        }
        catch
        {
            throw new Exception("Error deleting user");
        }
    }
}