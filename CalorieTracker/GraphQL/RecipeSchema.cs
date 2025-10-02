using GraphQL.Types;

namespace CalorieTracker.GraphQL
{
    public class RecipeSchema: Schema
    {
        public RecipeSchema(IServiceProvider provider) : base(provider)
        {
            Query = provider.GetRequiredService<RecipeQuery>();
            Mutation = provider.GetRequiredService<RecipeMutation>();
        }
    }
}
