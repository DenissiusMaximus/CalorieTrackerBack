using GraphQL.Types;

namespace CalorieTracker.GraphQL.Types
{
    public class LoginType
    {
        public string Login { get; set; }
        public string Password { get; set; }
    }
}
