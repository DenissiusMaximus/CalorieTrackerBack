using CalorieTracker.Graphql.Types;
using CalorieTracker.Models;
using CalorieTracker.Repositories;
using GraphQL;
using GraphQL.DataLoader;
using GraphQL.Types;

namespace CalorieTracker.GraphQL.Types
{
    public class IngredientType: ObjectGraphType<Ingredient>
    {
        public IngredientType(IDataLoaderContextAccessor accessor, IFoodItemRepository foodItemRepository) 
        {
            Field(x => x.Id);
            Field(x => x.RecipeId);
            Field(x => x.WeightGrams);
            Field<FoodItemType, FoodItem>("foodItem").ResolveAsync(context =>
            {
                var loader = accessor.Context.GetOrAddBatchLoader<int, FoodItem>(
                    "GetFoodItemsById",
                    (ids, ct) => foodItemRepository.GetByIdsAsync(ids, ct)
                );

                return loader.LoadAsync(context.Source.FoodItemId);
            });
        }
    }
}
