using GraphQL.Types;

namespace CalorieTracker.GraphQL
{
    public class MealTypeSchema: Schema
    {
        public MealTypeSchema(IServiceProvider provider): base(provider)
        {
            Query = provider.GetRequiredService<MealTypeQuery>();
            Mutation = provider.GetRequiredService<MealTypeMutation>();
        }
    }
}
