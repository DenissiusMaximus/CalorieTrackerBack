using System.Data;
using CalorieTracker.Graphql.Types;
using CalorieTracker.Models;
using CalorieTracker.Repositories;
using GraphQL;
using GraphQL.Types;

namespace CalorieTracker.Graphql;

public class CalorieLimitMutation : ObjectGraphType<object>
{
    public CalorieLimitMutation(ICalorieLimitRepository repo)
    {
        Field<CalorieLimitType>("add")
            .Arguments(new QueryArguments(
                new QueryArgument<NonNullGraphType<DecimalGraphType>> { Name = "limit" }
            ))
            .ResolveAsync(async context =>
            {
                var userContext = context.UserContext as GraphqlUserContext;
                var id = userContext?.UserId
                         ?? throw new InvalidOperationException();

                var limit = context.GetArgument<decimal>("limit");

                return repo.CreateCalorieLimit(id, limit);
            });
        
        Field<CalorieLimitType>("delete")
            .Arguments(new QueryArguments(
                new QueryArgument<NonNullGraphType<IntGraphType>> { Name = "id" }
            ))
            .ResolveAsync(async context =>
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
            });

    }
}