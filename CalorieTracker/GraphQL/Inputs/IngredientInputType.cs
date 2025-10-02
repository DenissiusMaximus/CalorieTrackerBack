using GraphQL.Types;

namespace CalorieTracker.GraphQL.Inputs
{
    public class IngredientInputType: InputObjectGraphType
    {
        public IngredientInputType() 
        {
            Field<NonNullGraphType<IntGraphType>>("foodItemId");
            Field<NonNullGraphType<DecimalGraphType>>("weightGrams");
        }
    }
}
