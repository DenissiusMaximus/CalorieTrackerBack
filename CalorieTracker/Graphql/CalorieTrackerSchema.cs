using GraphQL.Types;

namespace CalorieTracker.Graphql;

public class CalorieTrackerSchema : Schema
{
    public CalorieTrackerSchema(IServiceProvider provider) : base(provider)
    {
        Query = provider.GetRequiredService<CalorieTrackerQuery>(); 
        Mutation = provider.GetRequiredService<CalorieTrackerMutation>();
    }
}