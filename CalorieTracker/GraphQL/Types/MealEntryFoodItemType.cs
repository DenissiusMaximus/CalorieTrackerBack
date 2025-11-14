using CalorieTracker.Graphql.Types;
using CalorieTracker.Models;
using GraphQL.Types;

namespace CalorieTracker.GraphQL.Types;

public class MealEntryFoodItemType : ObjectGraphType<MealEntryFoodItem>
{
    public MealEntryFoodItemType()
    {
        Field<FoodItemType>("foodItem", resolve: ctx => ctx.Source.FoodItem);
        Field<NutritionsType>("nutritions", resolve: ctx => ctx.Source.Nutritions);
        Field(x => x.FoodEntryId);
        Field(x => x.WeightGrams);
    }
}