using GraphQL.Types;

namespace CalorieTracker.Graphql.Types
{
    public class NutrientInputType : InputObjectGraphType
    {
        public NutrientInputType()
        {
            Field<IntGraphType>("id");
            Field<NonNullGraphType<DecimalGraphType>>("fat");
            Field<NonNullGraphType<DecimalGraphType>>("protein");
            Field<NonNullGraphType<DecimalGraphType>>("carbohydrates");
            Field<NonNullGraphType<IntGraphType>>("foodItemId");
        }
    }
}
