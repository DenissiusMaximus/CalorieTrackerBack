using GraphQL.Types;

namespace CalorieTracker.Graphql
{
    public class CalorieTrackerSchema : Schema
    {
        public CalorieTrackerSchema(IServiceProvider provider)
            : base(provider)
        {
            
            Query = provider.GetRequiredService<Query>();
            Mutation = provider.GetRequiredService<CalorieMutation>();
            Mutation = provider.GetRequiredService<NutrientMutation>();
            Mutation = provider.GetRequiredService<FoodItemMutation>();
        }
    }
}
