using System.Data;
using CalorieTracker.Graphql.Types;
using CalorieTracker.Repositories;
using GraphQL;
using GraphQL.Types;

namespace CalorieTracker.Graphql;

public class CalorieLimitQuery : ObjectGraphType<object>
{
    public CalorieLimitQuery(IDbConnection db)
    {
        var repo = new CalorieLimitRepository(db);
        
        FieldAsync<CalorieLimitType>(
            name: "getLast",
            resolve: async context =>
            {
                var userContext = context.UserContext as GraphqlUserContext;
                var userId = userContext?.UserId
                         ?? throw new InvalidOperationException();
                
                var result = await repo.GetByUserId(userId);

                return result.Count > 0 ? result[^1] : null;
            }
        );

        FieldAsync<ListGraphType<CalorieLimitType>>(
            name: "getList",
            resolve: async context =>
            {
                var userContext = context.UserContext as GraphqlUserContext;
                var userId = userContext?.UserId
                         ?? throw new InvalidOperationException();
                
                return await repo.GetByUserId(userId);
            }
            );

    }
}