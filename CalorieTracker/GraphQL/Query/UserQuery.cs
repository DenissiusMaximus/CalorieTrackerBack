using System.Data;
using CalorieTracker.Repositories;
using GraphQL;
using GraphQL.Types;

namespace CalorieTracker.Graphql;

public partial class UserQuery : ObjectGraphType<Object> 
{
    public UserQuery(IUserRepository repo)
    {
        Field<BooleanGraphType>("ifLoginExists")
            .Arguments(new QueryArguments(
                new QueryArgument<NonNullGraphType<StringGraphType>> { Name = "login" }
            ))
            .ResolveAsync(async context =>
            {
                var login = context.GetArgument<string>("login");
                
                var user = await repo.GetByLogin(login);
                
                return user != null;
            });

    }
    
}