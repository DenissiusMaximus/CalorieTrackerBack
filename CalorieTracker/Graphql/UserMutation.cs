using CalorieTracker.Graphql.Types;
using CalorieTracker.Repositories;
using GraphQL;
using GraphQL.Types;

namespace CalorieTracker.Graphql;

public partial class CalorieTrackerMutation
{
    private void User()
    {
        var repo = new UserRepository(_db);
        
        FieldAsync<UserType>(
            name: "userRegistration",
            arguments: new QueryArguments(
                new QueryArgument<NonNullGraphType<StringGraphType>> { Name = "login" },
                new QueryArgument<NonNullGraphType<StringGraphType>> { Name = "password" }
            ),
            resolve: async context =>
            {
                var login = context.GetArgument<string>("login");
                var password = context.GetArgument<string>("password");
                
                var result = await repo.CreateUser(login, password);
                
                var token = _jwtService.GenerateToken(result.Id);
                
                return result;
            }
        );
    }
}