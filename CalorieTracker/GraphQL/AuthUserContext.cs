using System.Security.Claims;

namespace CalorieTracker.GraphQL
{
    public class AuthUserContext: Dictionary<string, object?>
    {
        public ClaimsPrincipal User { get; set; }
        public IResponseCookies ResponseCookies { get; set; }
        public IRequestCookieCollection RequestCookies { get; set; }

        public bool IsAuthenticated => User?.Identity?.IsAuthenticated ?? false;

        public int? UserId
        {
            get
            {
                if (IsAuthenticated)
                {
                    var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

                    if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
                    {
                        return userId;
                    }
                }

                return null;
            }
        }
    }
}
