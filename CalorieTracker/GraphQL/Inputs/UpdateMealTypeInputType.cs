using GraphQL.Types;

namespace CalorieTracker.GraphQL.Inputs
{
    public class UpdateMealTypeInputType: InputObjectGraphType
    {
        public UpdateMealTypeInputType() 
        {
            Field<NonNullGraphType<IntGraphType>>("id");
            Field<NonNullGraphType<StringGraphType>>("name");
            Field<NonNullGraphType<IntGraphType>>("userId");
        }
    }
}
