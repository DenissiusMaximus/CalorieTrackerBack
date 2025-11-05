using CalorieTracker.Models;
using GraphQL.Types;

namespace CalorieTracker.GraphQL.Types;

public class NutritionsType : ObjectGraphType<Nutritions>
{
    public NutritionsType()
    {
        Field(x => x.CalorieAmount);
        Field(x => x.Fat);
        Field(x => x.Protein);
        Field(x => x.Carbohydrates);
    }
}