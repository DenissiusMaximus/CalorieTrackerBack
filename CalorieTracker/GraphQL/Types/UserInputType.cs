using CalorieTracker.Models;
using GraphQL.Types;

namespace CalorieTracker.Graphql.Types;

public class UserInputType : InputObjectGraphType<User>
{
    public UserInputType()
    {
        Field(x => x.Id);
        Field(x => x.Login);
    }
}