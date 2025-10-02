using CalorieTracker.Models;
using GraphQL.Types;

namespace CalorieTracker.Graphql.Types
{
    public class CalorieType : ObjectGraphType<Calorie>
    {
        public CalorieType()
        {
            Name = "CalorieType";
            Field(c => c.Id);
            Field(c => c.CalorieAmount);
            Field(c => c.FoodItemId);
        }
    }
}
