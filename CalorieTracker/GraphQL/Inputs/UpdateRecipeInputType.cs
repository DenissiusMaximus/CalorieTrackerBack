using CalorieTracker.Models;
using GraphQL.Types;

namespace CalorieTracker.GraphQL.Inputs
{
    public class UpdateRecipeInputType: InputObjectGraphType
    {
        public UpdateRecipeInputType()
        {
            Field<NonNullGraphType<IntGraphType>>("id");
            Field<NonNullGraphType<StringGraphType>>("name");
            Field<StringGraphType>("description");
            Field<NonNullGraphType<ListGraphType<IngredientInputType>>>("ingredients");
        }
    }
}
