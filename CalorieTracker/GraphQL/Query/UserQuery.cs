using System.Data;
using CalorieTracker.GraphQL.Types;
using CalorieTracker.Repositories;
using GraphQL;
using GraphQL.Types;

namespace CalorieTracker.Graphql;

public partial class UserQuery : ObjectGraphType<Object> 
{
    public UserQuery(IUserRepository userRepo, ICalorieLimitRepository calorieLimitRepo)
    {
        Field<BooleanGraphType>("loginExists")
            .Arguments(new QueryArguments(
                new QueryArgument<NonNullGraphType<StringGraphType>> { Name = "login" }
            ))
            .ResolveAsync(async context =>
            {
                var login = context.GetArgument<string>("login");
                
                var user = await userRepo.GetByLogin(login);
                
                return user != null;
            });
        
        Field<UserInfoType>("getUserInfo")
            .ResolveAsync(async context =>
            {
                var id = context.GetUserId();
    
                var user = await userRepo.GetById(id);
                var calorieLimit = await calorieLimitRepo.GetByUserId(id);
                var last = calorieLimit.Count > 0 ? calorieLimit[^1] : null;
                
                return new
                {
                    User = user,
                    LastCalorieLimit = last
                };
            });
    }
    
}