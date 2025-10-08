using CalorieTracker.Graphql.Types;
using GraphQL;
using GraphQL.Types;

namespace CalorieTracker.Graphql;

public static class GraphQLExtensions
{
    public static int GetUserId(this IResolveFieldContext context)
    {
        var userContext = context.UserContext as GraphqlUserContext;
        
        if (userContext?.UserId == null)
            throw new ExecutionError("User is not authenticated");
        
        return userContext.UserId.Value;
    }
}