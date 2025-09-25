using CalorieTracker.GraphQL.Types;
using CalorieTracker.Repositories;
using GraphQL;
using GraphQL.Types;

namespace CalorieTracker.GraphQL
{
    public class AuthQuery: ObjectGraphType
    {
        public AuthQuery(UserRepository userRepository)
        {
            Field<UserType>(
                "getUser"
            ).Authorize().ResolveAsync(async context =>
            {
                var userContext = context.UserContext as AuthUserContext;

                var userId = userContext.UserId;

                var user = await userRepository.GetByLogin("test");

                return user;
            });
        }
    }
}
