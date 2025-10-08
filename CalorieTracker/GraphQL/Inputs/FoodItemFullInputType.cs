using GraphQL.Types;

namespace CalorieTracker.GraphQL.Inputs
{
    public class FoodItemFullInputType : InputObjectGraphType
    {
        public FoodItemFullInputType()
        {
            Field<NonNullGraphType<StringGraphType>>("name");
            Field<IntGraphType>("externalId");
            Field<DecimalGraphType>("calorieAmount");
            Field<DecimalGraphType>("fat");
            Field<DecimalGraphType>("protein");
            Field<DecimalGraphType>("carbohydrates");
        }
    }
}
