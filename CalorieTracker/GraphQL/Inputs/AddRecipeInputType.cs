using CalorieTracker.Models;
using GraphQL.Types;

namespace CalorieTracker.GraphQL.Inputs
{
    public class AddRecipeInputType: InputObjectGraphType
    {
        public AddRecipeInputType()
        {
            Field<NonNullGraphType<StringGraphType>>("name");
            Field<StringGraphType>("description");
            Field<NonNullGraphType<IntGraphType>>("userId");
            Field<ListGraphType<IngredientInputType>>("ingredients");
        }
    }
}
