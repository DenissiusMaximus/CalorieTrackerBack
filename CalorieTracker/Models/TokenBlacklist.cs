namespace CalorieTracker.Models;

public class TokenBlacklist
{
    public int Id { get; set; }

    public string Token { get; set; } = null!;

    public DateTime? ValidUntil { get; set; }
}