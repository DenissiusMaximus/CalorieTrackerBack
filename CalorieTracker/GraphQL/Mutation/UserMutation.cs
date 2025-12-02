using System.Data;
using CalorieTracker.Graphql.Types;
using CalorieTracker.Repositories;
using GraphQL;
using GraphQL.Types;

namespace CalorieTracker.Graphql;

public class UserMutation : ObjectGraphType<Object> 
{
    public UserMutation(IUserRepository userRepo, JwtService jwtService, ICalorieLimitRepository calorieLimitRepo)
    {
        Field<UserAuthType>("registration")
            .Arguments(new QueryArguments(
                new QueryArgument<NonNullGraphType<StringGraphType>> { Name = "login" },
                new QueryArgument<NonNullGraphType<StringGraphType>> { Name = "password" },
                new QueryArgument<DecimalGraphType> { Name = "calorieIntake" }
            ))
            .ResolveAsync(async context =>
            {
                var login = context.GetArgument<string>("login");
                var password = context.GetArgument<string>("password");
                var calorieIntake = context.GetArgument<decimal?>("calorieIntake");
                
                var user = await userRepo.CreateUser(login, password);
                
                if (calorieIntake.HasValue)
                {
                    await calorieLimitRepo.CreateCalorieLimit(user.Id, calorieIntake.Value);
                }
                
                var accessToken = jwtService.GenerateAccessToken(user.Id);
                var refreshToken = jwtService.GenerateRefreshToken(user.Id);
                
                return new {user, accessToken, refreshToken};
            });
        
        Field<UserAuthType>("login")
            .Arguments(new QueryArguments(
                new QueryArgument<NonNullGraphType<StringGraphType>> { Name = "login" },
                new QueryArgument<NonNullGraphType<StringGraphType>> { Name = "password" }
            ))
            .ResolveAsync(async context =>
            {
                var login = context.GetArgument<string>("login");
                var password = context.GetArgument<string>("password");
                
                var user = await userRepo.ValidateUser(login, password);
                
                if(user == null)
                    return null;
                
                var accessToken = jwtService.GenerateAccessToken(user.Id);
                var refreshToken = jwtService.GenerateRefreshToken(user.Id);
                
                return new {user, accessToken, refreshToken};
            });
        
        Field<BooleanGraphType>("delete")
            .Arguments(new QueryArguments(
                new QueryArgument<NonNullGraphType<StringGraphType>> { Name = "login" },
                new QueryArgument<NonNullGraphType<StringGraphType>> { Name = "password" }
            ))
            .ResolveAsync(async context =>
            {
                var login = context.GetArgument<string>("login");
                var password = context.GetArgument<string>("password");
                
                var id = context.GetUserId();
                
                var userToDelete = await userRepo.GetByLogin(login);

                if (userToDelete == null || userToDelete.Id != id)
                    return false;
                
                var user = await userRepo.DeleteUser(login, password);
                
                return user is null;
            });
        
        Field<StringGraphType>("refreshToken")
            .Arguments(new QueryArguments(
                new QueryArgument<NonNullGraphType<StringGraphType>> { Name = "refreshToken" }
            ))
            .ResolveAsync(async context =>
            {
                var refreshToken = context.GetArgument<string>("refreshToken");
                
                var userId = await jwtService.ValidateRefreshToken(refreshToken)
                             ?? throw new ExecutionError("Invalid refresh token");
                
                var newAccessToken = jwtService.GenerateAccessToken(userId);
                
                return newAccessToken;
            });
        
        Field<BooleanGraphType>("logout")
            .Arguments(new QueryArguments(
                new QueryArgument<NonNullGraphType<StringGraphType>> { Name = "accessToken" },
                new QueryArgument<NonNullGraphType<StringGraphType>> { Name = "refreshToken" }
            ))
            .ResolveAsync(async context =>
            {
                var accessToken = context.GetArgument<string>("accessToken");
                var refreshToken = context.GetArgument<string>("refreshToken");

                var blackListAccess = await jwtService.BlacklistToken(accessToken);
                var blackListRefresh = await jwtService.BlacklistToken(refreshToken);
                
                if (blackListAccess == null || blackListRefresh == null)
                    return false;
                
                return blackListRefresh.Value && blackListAccess.Value;
            });

        Field<UserType>("changeLogin")
           .Arguments(new QueryArguments(
               new QueryArgument<NonNullGraphType<StringGraphType>> { Name = "login" },
               new QueryArgument<NonNullGraphType<StringGraphType>> { Name = "password" }
           ))
           .ResolveAsync(async context =>
           {
               var login = context.GetArgument<string>("login");
               var password = context.GetArgument<string>("password");

               var userId = context.GetUserId();

               return await userRepo.ChangeLogin(login, password, userId);
           });


        //TEST
        Field<StringGraphType>("getUserId")
            .ResolveAsync(async context =>
            {
                var id = context.GetUserId();
                
                return id.ToString();
            });
        
    }

}