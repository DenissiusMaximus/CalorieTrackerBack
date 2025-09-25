using CalorieTracker.Models;
using GraphQL.Types;

namespace CalorieTracker.GraphQL.Types
{
    public class UserType: ObjectGraphType<User>
    {
        public UserType()
        {
            Field(x => x.Id);
            Field(x => x.Login);
        }
    }
}
