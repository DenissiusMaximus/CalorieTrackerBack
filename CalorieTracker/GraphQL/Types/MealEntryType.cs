using CalorieTracker.GraphQL.Types;
using CalorieTracker.Models;
using GraphQL.Types;

namespace CalorieTracker.Graphql.Types;

public class MealEntryType : ObjectGraphType<MealEntryFull>
{
    public MealEntryType()
    {
        Field<MealTypeType>("mealType", resolve: ctx => ctx.Source.MealType);
        Field<NutritionsType>("nutritions", resolve: ctx => ctx.Source.Nutritions);
        Field<ListGraphType<RecipeType>>("recipes", resolve: ctx => ctx.Source.Recipes);
        Field<ListGraphType<FoodItemType>>("foodItems", resolve: ctx => ctx.Source.FoodItems);
        Field(x => x.ConsumedAt);
    }
}