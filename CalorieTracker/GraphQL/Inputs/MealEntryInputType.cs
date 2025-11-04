using CalorieTracker.Models;
using GraphQL.Types;

namespace CalorieTracker.Graphql.Types;

public class MealEntryInputType : InputObjectGraphType<MealEntry>
{
    public MealEntryInputType()
    {
        Field<StringGraphType>("id");
        Field<StringGraphType>("userId");
        Field<IntGraphType>("mealTypeId");
        Field<DateTimeGraphType>("consumedAt");
    }
}