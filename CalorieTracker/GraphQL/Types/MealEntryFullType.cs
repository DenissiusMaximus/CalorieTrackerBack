using CalorieTracker.Graphql.Types;
using GraphQL.Types;

namespace CalorieTracker.GraphQL.Types;

public class MealEntryFullType : ObjectGraphType
{
    public MealEntryFullType()
    {
        Field<NutritionsType>("nutritions");
        Field<ListGraphType<MealEntryType>>("mealEntries");
        
    }
}