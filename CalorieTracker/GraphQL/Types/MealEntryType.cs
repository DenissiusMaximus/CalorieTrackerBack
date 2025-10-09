using CalorieTracker.GraphQL.Types;
using CalorieTracker.Models;
using GraphQL.Types;

namespace CalorieTracker.Graphql.Types;

public class MealEntryType : ObjectGraphType<MealEntry>
{
    public MealEntryType()
    {
        Field(x => x.Id);
        Field(x => x.UserId);
        Field(x => x.WeightGrams);
        Field(x => x.MealTypeId);
        Field(x => x.ConsumedAt);
    }
}