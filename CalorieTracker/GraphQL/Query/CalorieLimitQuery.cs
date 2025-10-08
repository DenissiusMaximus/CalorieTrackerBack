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
                var userContext = context.UserContext as GraphqlUserContext;
                var userId = userContext?.UserId
                         ?? throw new InvalidOperationException();
                
                var result = await repo.GetByUserId(userId);

                return result.Count > 0 ? result[^1] : null;
            });

        Field<ListGraphType<CalorieLimitType>>("getList")
            .ResolveAsync(async context =>
            {
                var userContext = context.UserContext as GraphqlUserContext;
                var userId = userContext?.UserId
                         ?? throw new InvalidOperationException();
                
                return await repo.GetByUserId(userId);
            });

    }
}