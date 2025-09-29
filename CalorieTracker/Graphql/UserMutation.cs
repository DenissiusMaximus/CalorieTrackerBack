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
        
        FieldAsync<UserAuthType>(
            name: "userRegistration",
            arguments: new QueryArguments(
                new QueryArgument<NonNullGraphType<StringGraphType>> { Name = "login" },
                new QueryArgument<NonNullGraphType<StringGraphType>> { Name = "password" }
            ),
            resolve: async context =>
            {
                var login = context.GetArgument<string>("login");
                var password = context.GetArgument<string>("password");
                
                var user = await repo.CreateUser(login, password);
                
                var token = _jwtService.GenerateToken(user.Id);
                
                return new {user, token};
            }
        );
        
        FieldAsync<UserAuthType>(
            name: "userLogin",
            arguments: new QueryArguments(
                new QueryArgument<NonNullGraphType<StringGraphType>> { Name = "login" },
                new QueryArgument<NonNullGraphType<StringGraphType>> { Name = "password" }
            ),
            resolve: async context =>
            {
                var login = context.GetArgument<string>("login");
                var password = context.GetArgument<string>("password");
                
                var user = await repo.ValidateUser(login, password);
                
                var token = _jwtService.GenerateToken(user.Id);
                
                return new {user, token};
            }
        );
        
        FieldAsync<BooleanGraphType>(
            name: "deleteUser",
            arguments: new QueryArguments(
                new QueryArgument<NonNullGraphType<StringGraphType>> { Name = "login" },
                new QueryArgument<NonNullGraphType<StringGraphType>> { Name = "password" }
            ),
            resolve: async context =>
            {
                var login = context.GetArgument<string>("login");
                var password = context.GetArgument<string>("password");
                
                var token = GetCurrentUser();
                
                if (token == "No token")
                    throw new ExecutionError("Unauthorized");
                
                var jwtUserId = _jwtService.ValidateToken(token);
                var userToDelete = await repo.GetByLogin(login);
                
                if (userToDelete == null || userToDelete.Id != jwtUserId)
                    throw new ExecutionError("You can delete only your own account");
                
                var user = await repo.DeleteUser(login, password);
                
                return user is null;
            }
        );
        
        //TEST
        FieldAsync<StringGraphType>(
            name: "testToken",
            resolve: async context =>
            {
                var userContext = context.UserContext as GraphqlUserContext;
                var token = userContext?.UserId;
                
                return token.ToString();
            }
        );
        
    }
    
    public string GetCurrentUser()
    {
        var token = _httpContextAccessor.HttpContext.Items["JwtToken"] as string;
        return token ?? "No token";
    }
}