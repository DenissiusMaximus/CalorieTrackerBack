using CalorieTracker.Models;
using GraphQL.Types;

namespace CalorieTracker.GraphQL.Types
{
    public class IngredientType: ObjectGraphType<Ingredient>
    {
        public IngredientType() 
        {
            Field(x => x.Id);
            Field(x => x.RecipeId);
            Field(x => x.WeightGrams);
            // Field<FoodItemType>("foodItem").Resolve(context => context.Source.FoodItem);
        }
    }
}
