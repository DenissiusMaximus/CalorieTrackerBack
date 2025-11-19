using CalorieTracker.Models;
using CalorieTracker.Repositories;
using GraphQL.Types;

namespace CalorieTracker.GraphQL.Types
{
    public class RecipeType : ObjectGraphType<Recipe>
    {
        public RecipeType(IRecipeRepository recipeRepository)
        {
            Field(x => x.Id);
            Field(x => x.Name);
            Field(x => x.Description);
            Field(x => x.UserId);
            Field(x => x.CreatedAt);

            Field<ListGraphType<IngredientType>>("ingredients").ResolveAsync(async context => await recipeRepository.GetIngridientsAsync(context.Source.Id));
        }
    }
}