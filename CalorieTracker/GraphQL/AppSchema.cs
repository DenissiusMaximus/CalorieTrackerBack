using GraphQL.Instrumentation;
using GraphQL.Types;

namespace CalorieTracker.Graphql;

public class AppSchema : Schema
{
    public AppSchema(IServiceProvider provider) : base(provider)
    {
        Query = provider.GetRequiredService<AppQuery>(); 
        Mutation = provider.GetRequiredService<AppMutation>();
        
    }
}