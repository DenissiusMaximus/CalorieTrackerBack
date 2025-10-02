using CalorieTracker.Models;

namespace CalorieTracker.Services
{
    public interface IJwtService
    {
        string GenerateToken(User user);
        bool ValidateToken(string token);
        int GetUserId(string token);
    }
}
