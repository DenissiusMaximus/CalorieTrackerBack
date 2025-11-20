using CalorieTracker.Graphql.Types;
using CalorieTracker.Models;
using CalorieTracker.Repositories;
using GraphQL.Types;

namespace CalorieTracker.GraphQL.Types
{
    public class IngredientType: ObjectGraphType<Ingredient>
    {
        public IngredientType(IFoodItemRepository foodItemRepository) 
        {
            Field(x => x.Id);
            Field(x => x.RecipeId);
            Field(x => x.WeightGrams);
            Field<FoodItemType>("foodItem").ResolveAsync(async context => await foodItemRepository.GetByIdAsync(context.Source.FoodItemId));
        }
    }
}
