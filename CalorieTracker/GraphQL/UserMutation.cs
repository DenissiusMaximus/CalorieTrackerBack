using System.Data;
using CalorieTracker.Graphql.Types;
using CalorieTracker.Repositories;
using GraphQL;
using GraphQL.Types;

namespace CalorieTracker.Graphql;

public class UserMutation : ObjectGraphType<Object> 
{
    public UserMutation(IDbConnection db, JwtService jwtService)
    {
        var repo = new UserRepository(db);
        
        FieldAsync<UserAuthType>(
            name: "registration",
            arguments: new QueryArguments(
                new QueryArgument<NonNullGraphType<StringGraphType>> { Name = "login" },
                new QueryArgument<NonNullGraphType<StringGraphType>> { Name = "password" }
            ),
            resolve: async context =>
            {
                var login = context.GetArgument<string>("login");
                var password = context.GetArgument<string>("password");
                
                var user = await repo.CreateUser(login, password);
                
                var accessToken = jwtService.GenerateAccessToken(user.Id);
                var refreshToken = jwtService.GenerateRefreshToken(user.Id);
                
                return new {user, accessToken, refreshToken};
            }
        );
        
        FieldAsync<UserAuthType>(
            name: "login",
            arguments: new QueryArguments(
                new QueryArgument<NonNullGraphType<StringGraphType>> { Name = "login" },
                new QueryArgument<NonNullGraphType<StringGraphType>> { Name = "password" }
            ),
            resolve: async context =>
            {
                var login = context.GetArgument<string>("login");
                var password = context.GetArgument<string>("password");
                
                var user = await repo.ValidateUser(login, password)
                    ?? throw new ExecutionError("Invalid login or password");
                
                var accessToken = jwtService.GenerateAccessToken(user.Id);
                var refreshToken = jwtService.GenerateRefreshToken(user.Id);
                
                return new {user, accessToken, refreshToken};
            }
        );
        
        FieldAsync<BooleanGraphType>(
            name: "delete",
            arguments: new QueryArguments(
                new QueryArgument<NonNullGraphType<StringGraphType>> { Name = "login" },
                new QueryArgument<NonNullGraphType<StringGraphType>> { Name = "password" }
            ),
            resolve: async context =>
            {
                var login = context.GetArgument<string>("login");
                var password = context.GetArgument<string>("password");
                
                var userContext = context.UserContext as GraphqlUserContext;
                
                var id = userContext?.UserId
                    ?? throw new ExecutionError("Unauthorized");

                
                var userToDelete = await repo.GetByLogin(login);
                
                if (userToDelete == null || userToDelete.Id != id)
                    throw new ExecutionError("You can delete only your own account");
                
                var user = await repo.DeleteUser(login, password);
                
                return user is null;
            }
        );
        
        FieldAsync<StringGraphType>(
            name: "refreshToken",
            arguments: new QueryArguments(
                new QueryArgument<NonNullGraphType<StringGraphType>> { Name = "refreshToken" }
            ),
            resolve: async context =>
            {
                var refreshToken = context.GetArgument<string>("refreshToken");
                
                var userId = jwtService.ValidateToken(refreshToken)
                    ?? throw new ExecutionError("Invalid refresh token");
                
                var newAccessToken = jwtService.GenerateAccessToken(userId);
                
                return newAccessToken;
            }
        );
        
        
        //TEST
        FieldAsync<StringGraphType>(
            name: "testToken",
            resolve: async context =>
            {
                var userContext = context.UserContext as GraphqlUserContext;
                var id = userContext?.UserId;
                
                return id.ToString();
            }
        );
        
    }

}