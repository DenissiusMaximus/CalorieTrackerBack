using CalorieTracker.Models;
using GraphQL.Types;

namespace CalorieTracker.Graphql.Types;

public class UserAuthType : ObjectGraphType
{
    public UserAuthType()
    {
        Field<UserType>("user");
        Field<StringGraphType>("accessToken");
        Field<StringGraphType>("refreshToken");
    }
}