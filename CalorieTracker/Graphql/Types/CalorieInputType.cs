using GraphQL.Types;

namespace CalorieTracker.Graphql.Types
{
    public class CalorieInputType : InputObjectGraphType
    {
        public CalorieInputType()
        {
            Field<IntGraphType>("id");
            Field<NonNullGraphType<DecimalGraphType>>("calorieAmount");
            Field<NonNullGraphType<IntGraphType>>("foodItemId");
        }
    }
}
