using CalorieTracker.Graphql.Types;
using GraphQL.Types;

namespace CalorieTracker.GraphQL.Types;

public class MealEntryFullType : ObjectGraphType
{
    public MealEntryFullType()
    {
        Field<MealEntryType>("mealEntry");
        Field<ListGraphType<FoodItemType>>("foodItems");
        Field<ListGraphType<RecipeType>>("recipes");
    }
}