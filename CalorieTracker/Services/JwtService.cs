using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CalorieTracker.Repositories;
using Microsoft.IdentityModel.Tokens;

public class JwtService
{
    private readonly string _accessSecret;
    private readonly string _refreshSecret;
    private ITokenBlacklistRepository _tokenBlacklistRepo;

    public JwtService(IConfiguration configuration, ITokenBlacklistRepository tokenBlacklistRepo)
    {
        var accessSecret = configuration.GetValue<string>("Jwt:SecretAccess")
                           ?? throw new Exception("JWT access secret not found");
        var refreshSecret = configuration.GetValue<string>("Jwt:SecretRefresh")
                            ?? throw new Exception("JWT refresh secret not found");

        _refreshSecret = refreshSecret;
        _accessSecret = accessSecret;
        _tokenBlacklistRepo = tokenBlacklistRepo;
    }

    public string GenerateAccessToken(int id)
        => GenerateToken(id, () => DateTime.UtcNow.AddMinutes(15), _accessSecret);

    public string GenerateRefreshToken(int id)
        => GenerateToken(id, () => DateTime.UtcNow.AddDays(30), _refreshSecret);

    public async Task<int?> ValidateAccessToken(string token)
        => await ValidateToken(token, _accessSecret);

    public async Task<int?> ValidateRefreshToken(string token)
        => await ValidateToken(token, _refreshSecret);

    public string GenerateToken(int id, Func<DateTime> addLifeTime, string secret)
    {
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, id.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var key = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            claims: claims,
            expires: addLifeTime(),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
    
    public async Task<bool?> BlacklistToken(string token)
    {
        var userId = await ValidateToken(token, _accessSecret);
        
        var expires = GetTokenExpiration(token);

        if (expires == null)
            return null;
        
        return await _tokenBlacklistRepo.AddTokenToBlacklistAsync(token, expires.Value);
    }
    
    public DateTime? GetTokenExpiration(string token)
    {
        try
        {
            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);
            return jwt.ValidTo;
        }
        catch
        {
            return null;
        }
    }   

    public async Task<int?> ValidateToken(string token, string secret)
    {
        try
        {
            var isBlacklisted = await _tokenBlacklistRepo.IsTokenBlacklistedAsync(token);
            
            if(isBlacklisted)
            {
                return null;
            }
            
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(secret);

            var parameters = new TokenValidationParameters
            {
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ClockSkew = TimeSpan.Zero
            };

            var principal = tokenHandler.ValidateToken(token, parameters, out var validatedToken);

            var userIdClaim = principal.FindFirst(JwtRegisteredClaimNames.Sub)
                              ?? principal.FindFirst(ClaimTypes.NameIdentifier);
            
            
            if (userIdClaim != null && int.TryParse(userIdClaim.Value, out var userId))
            {
                return userId;
            }

            return null;
        }
        catch
        {
            return null;
        }
    }
}