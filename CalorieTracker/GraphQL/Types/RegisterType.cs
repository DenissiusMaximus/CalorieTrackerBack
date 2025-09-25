using GraphQL.Types;

namespace CalorieTracker.GraphQL.Types
{
    public class RegisterType
    {
        public string Login { get; set; }
        public string Password { get; set; }
    }
}
