using GraphQL.Types;

namespace CalorieTracker.Graphql.Types
{
    public class FoodItemInputType : InputObjectGraphType
    {
        public FoodItemInputType()
        {
            Field<IntGraphType>("id");
            Field<NonNullGraphType<StringGraphType>>("name");
            Field<IntGraphType>("userId");
            Field<IntGraphType>("externalId");
        }
    }
}
