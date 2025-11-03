using CalorieTracker.Graphql.Types;
using GraphQL.Types;

namespace CalorieTracker.GraphQL.Types;

public class MealTypeFullInfoType : ObjectGraphType
{
    public MealTypeFullInfoType()
    {
        Field<MealTypeType>("mealType");
        Field<NutrientType>("nutrients");
        Field<ListGraphType<MealEntryFullType>>("mealEntriesFull");
    }
}