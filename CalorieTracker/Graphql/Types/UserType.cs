using CalorieTracker.Models;
using GraphQL.Types;

namespace CalorieTracker.Graphql.Types;

public class UserType : ObjectGraphType<User>
{
    public UserType()
    {
        Field(x => x.Id, nullable: true);
        Field(x => x.Login, nullable: true);
    }
}