using CalorieTracker.Graphql.Types;
using GraphQL.Types;

namespace CalorieTracker.GraphQL.Types;

public class UserInfoType : ObjectGraphType
{
    public UserInfoType()
    {
        Field<UserType>("user");
        Field<ListGraphType<CalorieLimitType>>("calorieLimits");
    }
}