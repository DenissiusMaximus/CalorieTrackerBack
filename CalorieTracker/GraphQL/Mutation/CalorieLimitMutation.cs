using System.Data;
using CalorieTracker.Graphql.Types;
using CalorieTracker.Models;
using CalorieTracker.Repositories;
using GraphQL;
using GraphQL.Types;

namespace CalorieTracker.Graphql;

public class CalorieLimitMutation : ObjectGraphType<object>
{
    public CalorieLimitMutation(IServiceProvider sp)
    {
        var repo = sp.GetRequiredService<ICalorieLimitRepository>();
        
        FieldAsync<CalorieLimitType>(
            name: "add",
            arguments: new QueryArguments(
                new QueryArgument<NonNullGraphType<DecimalGraphType>> { Name = "limit" }
            ),
            resolve: async context =>
            {
                var userContext = context.UserContext as GraphqlUserContext;
                var id = userContext?.UserId
                         ?? throw new InvalidOperationException();

                var limit = context.GetArgument<decimal>("limit");

                return repo.CreateCalorieLimit(id, limit);
            }
        );
        
        FieldAsync<CalorieLimitType>(
            name: "delete",
            arguments: new QueryArguments(
                new QueryArgument<NonNullGraphType<IntGraphType>> { Name = "id" }
            ),
            resolve: async context =>
            {
                var userContext = context.UserContext as GraphqlUserContext;
                var userId = userContext?.UserId
                         ?? throw new InvalidOperationException();

                var limitId = context.GetArgument<int>("id");

                var limits = await repo.GetByUserId(userId);
                var exists = limits.Contains(limits.FirstOrDefault(l => l.Id == limitId));
                
                if (!exists)
                {
                    throw new ExecutionError("You can only delete your own calorie limits");
                }
                
                return await repo.DeleteCalorieLimit(limitId);
            }
        );

    }
}