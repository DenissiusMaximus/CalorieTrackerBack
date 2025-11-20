using CalorieTracker.Models;
using CalorieTracker.Repositories;
using GraphQL;
using GraphQL.DataLoader;
using GraphQL.Types;

namespace CalorieTracker.GraphQL.Types
{
    public class RecipeType : ObjectGraphType<Recipe>
    {
        public RecipeType(IDataLoaderContextAccessor accessor, IRecipeRepository recipeRepository)
        {
            Field(x => x.Id);
            Field(x => x.Name);
            Field(x => x.Description);
            Field(x => x.UserId);
            Field(x => x.CreatedAt);

            Field<ListGraphType<IngredientType>, IEnumerable<Ingredient>>("ingredients").ResolveAsync(context =>
            {
                var loader = accessor.Context.GetOrAddCollectionBatchLoader<int, Ingredient>(
                    "GetIngredientsByRecipeId",
                    (recipeIds, ct) => recipeRepository.GetIngredientsByRecipeIdsAsync(recipeIds, ct)
                );

                return loader.LoadAsync(context.Source.Id);
            });
        }
    }
}