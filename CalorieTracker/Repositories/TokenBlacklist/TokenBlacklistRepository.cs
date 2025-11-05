using System.Data;
using Dapper;

namespace CalorieTracker.Repositories;

public class TokenBlacklistRepository : ITokenBlacklistRepository
{
    private IDbConnection _db;

    public TokenBlacklistRepository(IDbConnection db)
    {
        _db = db;
    }

    public async Task<bool> DeleteTokenAsync(string token)
    {
        var sql = "DELETE FROM Token_Blacklist WHERE token = @token";
        return await _db.ExecuteAsync(sql, new { token }) > 0;
    }
    
    public async Task<bool> DeleteExpiredTokensAsync()
    {
        var sql = "DELETE FROM Token_Blacklist WHERE valid_until <= getutcdate()";
        return await _db.ExecuteAsync(sql) > 0;
    }
    
    public async Task<bool> AddTokenToBlacklistAsync(string token, DateTime validUntil)
    {
        var sql = "INSERT INTO Token_Blacklist (token, valid_until) VALUES (@token, @validUntil)";
        
        await DeleteExpiredTokensAsync();
        
        return await _db.ExecuteAsync(sql, new { token, validUntil }) > 0;
    }
    
    public async Task<bool> IsTokenBlacklistedAsync(string token)
    {
        var sql = "SELECT COUNT(1) FROM Token_Blacklist WHERE token = @token AND valid_until > getutcdate()";
        var count = await _db.ExecuteScalarAsync<int>(sql, new { token });
        return count > 0;
    }
}