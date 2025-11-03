namespace CalorieTracker.Repositories;

public interface ITokenBlacklistRepository
{
    Task<bool> DeleteTokenAsync(string token);
    Task<bool> DeleteExpiredTokensAsync();
    Task<bool> AddTokenToBlacklistAsync(string token, DateTime validUntil);
    Task<bool> IsTokenBlacklistedAsync(string token);
}