using System.Data;
using CalorieTracker.Graphql.Types;
using CalorieTracker.Repositories;
using GraphQL;
using GraphQL.Types;

namespace CalorieTracker.Graphql;

public class CalorieLimitQuery : ObjectGraphType<object>
{
    public CalorieLimitQuery(ICalorieLimitRepository repo)
    {
        Field<CalorieLimitType>("getLast")
            .ResolveAsync(async context =>
            {
                var userId =  context.GetUserId();
                
                var result = await repo.GetByUserId(userId);

                return result.Count > 0 ? result[^1] : null;
            });

        Field<ListGraphType<CalorieLimitType>>("getList")
            .ResolveAsync(async context =>
            {
                var userId =  context.GetUserId();
                
                return await repo.GetByUserId(userId);
            });

        Field<CalorieLimitType>("getByDate")
            .Argument<NonNullGraphType<DateTimeGraphType>> ("date")
            .ResolveAsync(async context =>
            {
                var date = context.GetArgument<DateTime>("date");
                var userId = context.GetUserId();

                return await repo.GetByDate(date, userId);
            });

    }
}