using GraphQL.Types;

namespace CalorieTracker.GraphQL.Inputs
{
    public class AddMealTypeInputType: InputObjectGraphType
    {
        public AddMealTypeInputType() 
        {
            Field<NonNullGraphType<StringGraphType>>("name");
            Field<NonNullGraphType<IntGraphType>>("userId");
        }
    }
}
