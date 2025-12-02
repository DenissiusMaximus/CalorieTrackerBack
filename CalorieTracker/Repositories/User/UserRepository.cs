using System.Data;
using CalorieTracker.Models;
using CalorieTracker.Services;
using Dapper;
using GraphQL;

namespace CalorieTracker.Repositories;

public class UserRepository : IUserRepository
{
    private IDbConnection _db;

    public UserRepository(IDbConnection db)
    {
        _db = db;
    }

    public async Task<User?> GetById(int id)
    {
        var sql = "SELECT id, login, password_hash AS PasswordHash, salt FROM [User] WHERE id = @id";
        var result = await _db.QueryFirstOrDefaultAsync<User>(sql, new { id });

        return result;
    }

    public async Task<User?> GetByLogin(string login)
    {
        var sql = "SELECT id, login, password_hash AS PasswordHash, salt FROM [User] WHERE login = @login";
        var result = await _db.QueryFirstOrDefaultAsync<User>(sql, new { login });

        return result;
    }

    public async Task<User?> CreateUser(string login, string password)
    {
        string passwordHash = HashAlgorithmService.HashPassword(password, out string stringSalt);

        var sql = "INSERT INTO [User] (login, password_hash, salt) VALUES (@login, @passwordHash, @stringSalt)";

        var result = await _db.ExecuteAsync(sql, new { login, passwordHash, stringSalt });

        return result > 0 ? await GetByLogin(login) : null;
    }

    public async Task<User?> ValidateUser(string login, string password)
    {
        var user = await GetByLogin(login);

        if (user == null)
            return null;

        if (user.Salt == null)
            throw new Exception("Salt is null");

        if (HashAlgorithmService.VerifyPassword(password, user.Salt, user.PasswordHash))
        {
            return user;
        }

        return null;
    }

    public async Task<User?> DeleteUser(string login, string password)
    {
        if (await ValidateUser(login, password) is null)
            throw new Exception("Invalid password");

        var sql = "DELETE FROM [User] WHERE login = @login";

        var result = await _db.ExecuteAsync(sql, new { login });

        return result > 0 ? await GetByLogin(login) : null;
    }

    public async Task<User?> ChangeLogin(string login, string password, int userId)
    {
        var user = await GetById(userId);
        if (user is null || await ValidateUser(user.Login, password) is null)
            return null;

        var sql = "UPDATE [User] SET login = @login WHERE id = @userId";

        var result = await _db.ExecuteAsync(sql, new { login, userId });

        return result > 0 ? await GetByLogin(login) : null;
    }
}