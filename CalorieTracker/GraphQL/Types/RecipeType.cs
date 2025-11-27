using CalorieTracker.Models;
using CalorieTracker.Repositories;
using CalorieTracker.Repositories.Nutrition;
using GraphQL;
using GraphQL.DataLoader;
using GraphQL.Types;

namespace CalorieTracker.GraphQL.Types
{
    public class RecipeType : ObjectGraphType<Recipe>
    {
        public RecipeType(IDataLoaderContextAccessor accessor, IRecipeRepository recipeRepository, INutritionsRepository nutritionsRepository)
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

            Field<DecimalGraphType, decimal>("weightGrams").ResolveAsync(async context =>
            {
                var ingredientsLoader = accessor.Context.GetOrAddCollectionBatchLoader<int, Ingredient>(
                    "GetIngredientsByRecipeId",
                    (recipeIds, ct) => recipeRepository.GetIngredientsByRecipeIdsAsync(recipeIds, ct)
                );

                var ingredientsResult = ingredientsLoader.LoadAsync(context.Source.Id);
                var ingredients = await ingredientsResult.GetResultAsync();

                if (ingredients == null || !ingredients.Any())
                    return 0m;

                return ingredients.Sum(i => i.WeightGrams);
            });


            Field<NutritionsType, Nutritions>("nutritions").ResolveAsync(async context =>
            {
                var ingredientsLoader = accessor.Context.GetOrAddCollectionBatchLoader<int, Ingredient>(
                    "GetIngredientsByRecipeId",
                    (recipeIds, ct) => recipeRepository.GetIngredientsByRecipeIdsAsync(recipeIds, ct)
                );

                var ingredientsResult = ingredientsLoader.LoadAsync(context.Source.Id);
                var ingredients = await ingredientsResult.GetResultAsync();

                if (ingredients == null || !ingredients.Any())
                    return null;

                var nutritionsLoader = accessor.Context.GetOrAddBatchLoader<int, Nutritions>(
                    "GetNutritionsByFoodItemIds",
                    (foodItemIds, ct) => nutritionsRepository.GetByFoodItemIdsAsync(foodItemIds, ct)
                );

                var tasks = ingredients.Select(async ing =>
                {
                    var nutritionsResult = nutritionsLoader.LoadAsync(ing.FoodItemId);
                    var n = await nutritionsResult.GetResultAsync();
                    return new { ing.WeightGrams, Nutritions = n };
                });

                var loaded = await Task.WhenAll(tasks);

                var total = new Nutritions();

                foreach (var x in loaded)
                {
                    if (x.Nutritions == null)
                        continue;

                    var factor = x.WeightGrams / 100m;

                    total.CalorieAmount += x.Nutritions.CalorieAmount * factor;
                    total.Fat += x.Nutritions.Fat * factor;
                    total.Protein += x.Nutritions.Protein * factor;
                    total.Carbohydrates += x.Nutritions.Carbohydrates * factor;
                }

                return total;
            });
        }
    }
}