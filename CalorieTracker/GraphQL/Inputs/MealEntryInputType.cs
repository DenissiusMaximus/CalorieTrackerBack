using CalorieTracker.Models;
using GraphQL.Types;

namespace CalorieTracker.Graphql.Types;

public class MealEntryInputType : InputObjectGraphType
{
    public MealEntryInputType()
    {
        Field<IntGraphType>("mealTypeId");
        Field<DecimalGraphType>("weightGrams");
        Field<DateTimeGraphType>("consumedAt");
        Field<IntGraphType>("recipeId");
        Field<IntGraphType>("foodItemId");
    }
}