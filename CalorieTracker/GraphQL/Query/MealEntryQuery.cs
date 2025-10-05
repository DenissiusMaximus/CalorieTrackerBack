using System.Data;
using CalorieTracker.Graphql.Types;
using CalorieTracker.Models;
using CalorieTracker.Repositories;
using GraphQL;
using GraphQL.Types;

namespace CalorieTracker.Graphql;

public class MealEntryQuery : ObjectGraphType<object>
{
    public MealEntryQuery(IServiceProvider sp)
    {
        var repo = sp.GetRequiredService<IMealEntryRepository>();
        
        FieldAsync<MealEntryType>(
            name: "getByUserId",
            resolve: async context =>
            {
                var userContext = context.UserContext as GraphqlUserContext;
                var id = userContext?.UserId
                         ?? throw new InvalidOperationException();
                
                return await repo.GetByUserId(id);
            }
        );
        
        FieldAsync<MealEntryType>(
            name: "getByMealEntryId",
            arguments: new QueryArguments(
            new QueryArgument<NonNullGraphType<IntGraphType>> { Name = "id" }
            ),
            resolve: async context =>
            {
                var userContext = context.UserContext as GraphqlUserContext;
                var userId = userContext?.UserId
                         ?? throw new InvalidOperationException();
                
                var id = context.GetArgument<int>("id");

                var res = await repo.GetById(id);
                
                if(res.UserId != userId)
                    throw new ExecutionError("You are not authorized to view this entry");
                
                return res;
            }
        );
        
        FieldAsync<MealEntryType>(
            name: "getByConsumedType",
            arguments: new QueryArguments(
                new QueryArgument<NonNullGraphType<DateGraphType>> { Name = "date" }
            ),
            resolve: async context =>
            {
                var userContext = context.UserContext as GraphqlUserContext;
                var userId = userContext?.UserId
                             ?? throw new InvalidOperationException();
                
                var consumedAt = context.GetArgument<DateTime>("date");
                
                var res = await repo.GetByConsumedAt(consumedAt);
                
                if(res.UserId != userId)
                    throw new ExecutionError("You are not authorized to view this entry");
                
                return res;
            }
        );
    }
}