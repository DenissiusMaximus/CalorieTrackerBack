using CalorieTracker.Models;
using GraphQL.Types;

namespace CalorieTracker.GraphQL.Types
{
    public class RecipeType: ObjectGraphType<Recipe>
    {
        public RecipeType() 
        {
            Field(x => x.Id);
            Field(x => x.Name);
            Field(x => x.Description);
            Field(x => x.UserId);
            Field(x => x.CreatedAt);

            Field<ListGraphType<IngredientType>>("ingredients").Resolve(context => context.Source.Ingredients);
        }
    }
}
